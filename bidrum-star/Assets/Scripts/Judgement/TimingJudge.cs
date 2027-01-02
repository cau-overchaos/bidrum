using System;
using System.Collections.Generic;
using System.Linq;
using BidrumStar.Inputs;
using BidrumStar.Songs;

namespace BidrumStar.Judgement
{
    /// <summary>Judges the timing accuracy of drum hits while a chart is played.</summary>
    public class TimingJudge
    {
        // Judgement windows in milliseconds, e.g. 33 means -33ms ~ +33ms
        private const double PPPPerfectTiming = 33;
        private const double PerfectTiming = 66;
        private const double GreatTiming = 99;
        private const double GoodTiming = 132;
        private const double BadTiming = 198;

        internal const int DefaultHealth = 1000;
        private const int MaxScorePerNote = 1000;

        internal struct PendingNote
        {
            public StickType Stick;
            public PaneType Pane;
            public double Timing;

            /// <summary>Hold duration in milliseconds, or null if it's a normal note.</summary>
            public double? Duration;

            /// <summary>Whether the other stick has a note which starts at the same timing.</summary>
            public bool IsSimultaneous;

            /// <summary>The combo increases at this interval in milliseconds while a hold note is held.</summary>
            public double ComboInterval;

            /// <summary>The timing until which a hold note must be held, or null if it's a normal note.</summary>
            public double? EndTiming => Timing + Duration;
        }

        /// <summary>A hold note whose start is already judged and which must be held until its end.</summary>
        private struct ActiveHold
        {
            public PendingNote Note;
            public HitAccuracy StartAccuracy;
            public long StartScore;

            /// <summary>How many times the combo is increased by holding.</summary>
            public int ComboCount;
        }

        // Notes that aren't judged yet, sorted by timing
        private readonly List<PendingNote> _pendingNotes;
        private readonly List<PendingNote> _completedNotes = new();
        private readonly List<PendingNote> _missedHolds = new();

        private readonly int[] _counts = new int[Enum.GetValues(typeof(HitAccuracy)).Length];
        private readonly double _rush;
        private ActiveHold? _leftHold;
        private ActiveHold? _rightHold;
        private int _combo;
        private int _maxCombo;
        private long _score;
        private int _health = DefaultHealth;

        /// <summary>The notes that aren't judged yet, sorted by timing.</summary>
        internal IReadOnlyList<PendingNote> PendingNotes => _pendingNotes;

        /// <summary>
        /// The normal notes hit and the hold notes held until the end, in the last <see cref="Process"/> call.
        /// </summary>
        internal IReadOnlyList<PendingNote> CompletedNotes => _completedNotes;

        /// <summary>
        /// The hold notes released early or never hit, which became a miss in the last <see cref="Process"/> call.
        /// </summary>
        internal IReadOnlyList<PendingNote> MissedHolds => _missedHolds;

        /// <summary>The note that the left stick is holding now, or null.</summary>
        internal PendingNote? LeftHold => _leftHold?.Note;

        /// <summary>The note that the right stick is holding now, or null.</summary>
        internal PendingNote? RightHold => _rightHold?.Note;

        /// <param name="chart">The chart to judge.</param>
        /// <param name="rush">
        /// The playback speed of the song. All times of this class are the real time, so the judgement isn't stricter
        /// even if the song is faster.
        /// </param>
        public TimingJudge(ChartData chart, double rush = 1)
        {
            _rush = rush;
            var chunks = chart.Chunks
                .Where(chunk => chunk.Type == ChunkType.Note && chunk.Note != null && chunk.Timing.HasValue)
                .ToList();
            var sticksByTiming = chunks.ToLookup(chunk => chunk.Timing.Value, chunk => chunk.Note.StickType);
            _pendingNotes = chunks
                .Select(chunk => new PendingNote
                {
                    Stick = chunk.Note.StickType,
                    Pane = chunk.Note.PaneType,
                    Timing = chunk.Timing.Value / rush,
                    Duration = chunk.Note.Duration / rush,
                    IsSimultaneous = sticksByTiming[chunk.Timing.Value].Any(stick => stick != chunk.Note.StickType),
                    ComboInterval = chunk.Note.BeatPerCombo * 60000 / (chart.Bpm * rush),
                })
                .OrderBy(note => note.Timing)
                .ToList();
        }

        /// <summary>Judges the notes. Call this every tick, even if there's no input.</summary>
        /// <remarks>
        /// A keydown is judged by when it started, not by <paramref name="tick"/>.
        /// A hold note is judged by its start timing. If the stick leaves the pane before the end of the note,
        /// the note is changed to a miss. Releasing late doesn't matter.
        /// The combo increases at the start of a hold note, every <see cref="NoteData.BeatPerCombo"/> beats while
        /// it's held, and once more when it's held until the end.
        /// Only the start changes the score and the health, unless the note becomes a miss.
        /// </remarks>
        /// <param name="leftStick">The input of the left stick, or null if it touches nothing.</param>
        /// <param name="rightStick">The input of the right stick, or null if it touches nothing.</param>
        /// <param name="tick">The time since the song started in milliseconds.</param>
        public JudgeResult Process(StickInput? leftStick, StickInput? rightStick, double tick)
        {
            // Only a keydown hits a note, and it's used for one note at most
            var leftHit = leftStick?.Type == StickInputType.KeyDown ? leftStick : null;
            var rightHit = rightStick?.Type == StickInputType.KeyDown ? rightStick : null;

            _completedNotes.Clear();
            _missedHolds.Clear();
            HitAccuracy? worst = null;

            // Process the holds first, because a stick can release a hold and hit another note in the same tick
            var isLeftHoldBroken = UpdateHold(ref _leftHold, leftStick, tick);
            var isRightHoldBroken = UpdateHold(ref _rightHold, rightStick, tick);
            if (isLeftHoldBroken || isRightHoldBroken)
            {
                worst = HitAccuracy.Miss;
            }

            var index = 0;
            while (index < _pendingNotes.Count)
            {
                var note = _pendingNotes[index];

                // The rest of the notes are too early to be judged
                if (tick - note.Timing < -BadTiming)
                {
                    break;
                }

                var isLeft = note.Stick == StickType.LeftStick;
                var hit = isLeft ? leftHit : rightHit;
                if (hit?.Pane != note.Pane)
                {
                    hit = null;
                }

                var difference = (hit?.StartAt ?? tick) - note.Timing;
                var absoluteDifference = Math.Abs(difference);
                var accuracy = GetAccuracy(absoluteDifference);
                var score = GetScore(absoluteDifference);

                if (accuracy != HitAccuracy.Miss)
                {
                    if (hit == null)
                    {
                        index++;
                        continue;
                    }

                    if (isLeft)
                    {
                        leftHit = null;
                    }
                    else
                    {
                        rightHit = null;
                    }

                    if (note.Duration.HasValue)
                    {
                        var hold = new ActiveHold
                        {
                            Note = note,
                            StartAccuracy = accuracy,
                            StartScore = score,
                        };
                        if (isLeft)
                        {
                            _leftHold = hold;
                        }
                        else
                        {
                            _rightHold = hold;
                        }
                    }
                    else
                    {
                        _completedNotes.Add(note);
                    }
                }
                else if (note.Duration.HasValue)
                {
                    _missedHolds.Add(note);
                }

                _pendingNotes.RemoveAt(index);
                _score += score;
                ApplyAccuracy(accuracy);
                if (worst == null || accuracy > worst)
                {
                    worst = accuracy;
                }
            }

            return new JudgeResult(worst, _combo, _health);
        }

        /// <summary>Creates a snapshot of the result so far.</summary>
        public ChartGameResult GetGameResult()
        {
            return new ChartGameResult
            {
                PPPPerfectCount = _counts[(int)HitAccuracy.PPPPerfect],
                PerfectCount = _counts[(int)HitAccuracy.Perfect],
                GreatCount = _counts[(int)HitAccuracy.Great],
                GoodCount = _counts[(int)HitAccuracy.Good],
                BadCount = _counts[(int)HitAccuracy.Bad],
                MissCount = _counts[(int)HitAccuracy.Miss],
                Combo = _combo,
                MaxCombo = _maxCombo,
                Score = _score,
                Health = _health,
                MaxHealth = DefaultHealth,
                Rush = _rush,
                Rank = GetRank(),
            };
        }

        /// <summary>
        /// The rank of the notes judged so far, or null if no note is judged or the speed of the song isn't normal.
        /// </summary>
        /// <remarks>
        /// The score is compared with the lowest score when all notes have a certain accuracy. The ranks between
        /// All Perfect (A) and All PPPPerfect (SSS+) divide that range.
        /// </remarks>
        private Rank? GetRank()
        {
            var noteCount = _counts.Sum();
            if (_rush != 1 || noteCount == 0)
            {
                return null;
            }

            if (_health <= 0)
            {
                return Rank.F;
            }

            var allPPPPerfect = GetScore(PPPPerfectTiming) * noteCount;
            var allPerfect = GetScore(PerfectTiming) * noteCount;
            if (_score >= allPerfect)
            {
                var progress = (double)(_score - allPerfect) / (allPPPPerfect - allPerfect);
                return progress switch
                {
                    >= 1 => Rank.SSSPlus,
                    >= 0.75 => Rank.SSS,
                    >= 0.625 => Rank.SSPlus,
                    >= 0.5 => Rank.SS,
                    >= 0.375 => Rank.SPlus,
                    >= 0.25 => Rank.S,
                    >= 0.125 => Rank.APlus,
                    _ => Rank.A,
                };
            }

            if (_score >= GetScore(GreatTiming) * noteCount)
            {
                return Rank.B;
            }

            if (_score >= GetScore(GoodTiming) * noteCount)
            {
                return Rank.C;
            }

            // The lowest score of Bad is 0 like Miss, so any score is better than All Miss
            return _score > 0 ? Rank.D : Rank.E;
        }

        /// <summary>Finishes the hold if its end is reached, or changes it to a miss if it's released early.</summary>
        /// <returns>Whether the hold is changed to a miss.</returns>
        private bool UpdateHold(ref ActiveHold? activeHold, StickInput? stick, double tick)
        {
            if (!(activeHold is { } hold))
            {
                return false;
            }

            if (tick >= hold.Note.EndTiming)
            {
                activeHold = null;
                _completedNotes.Add(hold.Note);
                IncreaseCombo(GetHoldComboCount(hold.Note, tick) - hold.ComboCount + 1);
                return false;
            }

            // A keydown on the same pane means that the stick was released in the meantime
            if (stick?.Type == StickInputType.KeyPress && stick?.Pane == hold.Note.Pane)
            {
                var comboCount = GetHoldComboCount(hold.Note, tick);
                IncreaseCombo(comboCount - hold.ComboCount);
                hold.ComboCount = comboCount;
                activeHold = hold;
                return false;
            }

            // Replace the start judgement, so that the note is counted only once
            activeHold = null;
            _missedHolds.Add(hold.Note);
            _counts[(int)hold.StartAccuracy]--;
            _score -= hold.StartScore;
            ApplyAccuracy(HitAccuracy.Miss);
            return true;
        }

        /// <summary>
        /// How many times the combo should have been increased by holding the note until the tick.
        /// The start and the end of the note aren't included.
        /// </summary>
        private static int GetHoldComboCount(PendingNote note, double tick)
        {
            if (!(note.ComboInterval > 0))
            {
                return 0;
            }

            // The duration is rounded to milliseconds, so a beat less than 1 ms before the end is the end itself
            var max = Math.Ceiling((note.Duration.Value - 1) / note.ComboInterval) - 1;
            var count = Math.Floor((tick - note.Timing) / note.ComboInterval);
            return (int)Math.Max(Math.Min(count, max), 0);
        }

        /// <summary>Updates the count, combo and health.</summary>
        private void ApplyAccuracy(HitAccuracy accuracy)
        {
            _counts[(int)accuracy]++;

            if (accuracy >= HitAccuracy.Bad)
            {
                _combo = 0;
            }
            else
            {
                IncreaseCombo(1);
            }

            // Health never recovers once it reaches zero
            if (_health > 0)
            {
                _health = Math.Clamp(_health + GetHealthChange(accuracy), 0, DefaultHealth);
            }
        }

        private void IncreaseCombo(int count)
        {
            _combo += count;
            _maxCombo = Math.Max(_maxCombo, _combo);
        }

        /// <summary>
        /// Full score within the PPPPerfect window, linearly decreasing to 0 at the end of the Bad window.
        /// </summary>
        private static long GetScore(double absoluteDifference)
        {
            var clamped = Math.Clamp(absoluteDifference, PPPPerfectTiming, BadTiming);
            return (long)((BadTiming - clamped) / (BadTiming - PPPPerfectTiming) * MaxScorePerNote);
        }

        private static HitAccuracy GetAccuracy(double absoluteDifference)
        {
            return absoluteDifference switch
            {
                <= PPPPerfectTiming => HitAccuracy.PPPPerfect,
                <= PerfectTiming => HitAccuracy.Perfect,
                <= GreatTiming => HitAccuracy.Great,
                <= GoodTiming => HitAccuracy.Good,
                <= BadTiming => HitAccuracy.Bad,
                _ => HitAccuracy.Miss,
            };
        }

        private static int GetHealthChange(HitAccuracy accuracy)
        {
            return accuracy switch
            {
                HitAccuracy.PPPPerfect => 50,
                HitAccuracy.Perfect => 50,
                HitAccuracy.Great => 10,
                HitAccuracy.Good => 0,
                HitAccuracy.Bad => -20,
                HitAccuracy.Miss => -50,
                _ => throw new ArgumentOutOfRangeException(nameof(accuracy), accuracy, null),
            };
        }
    }
}
