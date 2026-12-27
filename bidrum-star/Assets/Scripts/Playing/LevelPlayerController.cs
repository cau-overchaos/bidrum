using System;
using System.Collections.Generic;
using BidrumStar.Judgement;
using BidrumStar.Songs;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace BidrumStar.Playing
{
    /// <summary>
    /// Plays a level and determines what <see cref="LevelPlayer"/> renders.
    /// Call <see cref="StartLevel"/> once, and then <see cref="Process"/> every tick.
    /// </summary>
    [NoAutoStaticsCleanup] // Clear() does it
    public static class LevelPlayerController
    {
        /// <summary>How far a note moves during one beat, in units of the note width.</summary>
        private const double DistancePerBeat = 4;

        /// <summary>Anything farther than this from the judgement line isn't displayed.</summary>
        private const double MaxDisplayDistance = 40;

        // Durations in milliseconds
        private const double AccuracyDisplayDuration = 800;
        private const double HitNoteDisplayDuration = 150;

        private struct HitNote
        {
            public DisplayedNote Note;
            public double Tick;
        }

        private struct MissedHold
        {
            public TimingJudge.PendingNote Note;

            /// <summary>Where the remaining part of the note starts.</summary>
            public double StartTiming;
        }

        private static readonly List<DisplayedNote> _notes = new();
        private static readonly List<DisplayedHitNote> _displayedHitNotes = new();
        private static readonly List<DisplayedBeatGuideline> _beatGuidelines = new();
        private static readonly List<HitNote> _hitNotes = new();
        private static readonly List<MissedHold> _missedHolds = new();

        private static TimingJudge _judge;
        private static double _bpm;
        private static TimingJudge.PendingNote? _leftHold;
        private static TimingJudge.PendingNote? _rightHold;
        private static HitAccuracy? _lastAccuracy;
        private static double _lastAccuracyTick;

        /// <summary>Notes to display, including the holds that are being held or missed.</summary>
        public static IReadOnlyList<DisplayedNote> Notes => _notes;

        /// <summary>Notes that are just hit, or held until the end, and are fading out.</summary>
        public static IReadOnlyList<DisplayedHitNote> HitNotes => _displayedHitNotes;

        public static IReadOnlyList<DisplayedBeatGuideline> BeatGuidelines => _beatGuidelines;

        /// <summary>Null if there's no accuracy to display.</summary>
        public static DisplayedAccuracy? Accuracy { get; private set; }

        /// <summary>Null if there's no combo to display.</summary>
        public static DisplayedCombo? Combo { get; private set; }

        public static int Health { get; private set; }
        public static int MaxHealth => TimingJudge.DefaultHealth;

        public static void StartLevel(LevelData level)
        {
            Clear();
            _judge = new TimingJudge(level);
            _bpm = level.Bpm;
            Health = MaxHealth;
        }

        /// <summary>Stops the level and clears everything displayed.</summary>
        // Static values survive between plays in the Editor when the domain reload is disabled
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear()
        {
            _judge = null;
            _bpm = 0;
            _leftHold = null;
            _rightHold = null;
            _lastAccuracy = null;
            _lastAccuracyTick = 0;
            _notes.Clear();
            _hitNotes.Clear();
            _missedHolds.Clear();
            _displayedHitNotes.Clear();
            _beatGuidelines.Clear();
            Accuracy = null;
            Combo = null;
            Health = 0;
        }

        /// <summary>Judges the notes and updates what to display.</summary>
        /// <param name="leftStick">The pane that the left stick is touching now, or null.</param>
        /// <param name="rightStick">The pane that the right stick is touching now, or null.</param>
        /// <param name="tick">The current position of the song in milliseconds.</param>
        public static JudgeResult Process(PaneType? leftStick, PaneType? rightStick, double tick)
        {
            var judge = GetJudge();
            var result = judge.Process(leftStick, rightStick, tick);
            Health = result.CurrentHealth;

            UpdateAccuracyAndCombo(result, tick);
            UpdateMissedHolds(judge, tick);
            UpdateNotes(judge, tick);
            UpdateHitNotes(judge, tick);
            UpdateBeatGuidelines(tick);
            return result;
        }

        public static LevelGameResult GetGameResult()
        {
            return GetJudge().GetGameResult();
        }

        private static TimingJudge GetJudge()
        {
            return _judge ?? throw new InvalidOperationException("The level isn't started. Call StartLevel first.");
        }

        private static void UpdateAccuracyAndCombo(JudgeResult result, double tick)
        {
            if (result.Accuracy.HasValue)
            {
                _lastAccuracy = result.Accuracy;
                _lastAccuracyTick = tick;
            }

            var progress = (float)((tick - _lastAccuracyTick) / AccuracyDisplayDuration);
            if (_lastAccuracy.HasValue && progress <= 1)
            {
                Accuracy = new DisplayedAccuracy(_lastAccuracy.Value, progress);
                Combo = new DisplayedCombo(result.CurrentCombo, progress);
            }
            else
            {
                Accuracy = null;
                Combo = null;
            }
        }

        private static void UpdateMissedHolds(TimingJudge judge, double tick)
        {
            foreach (var note in judge.MissedHolds)
            {
                // The part that was already held is gone. A note that was never hit remains whole.
                var wasHeld = note.Equals(_leftHold) || note.Equals(_rightHold);
                _missedHolds.Add(new MissedHold
                {
                    Note = note,
                    StartTiming = wasHeld ? Math.Max(note.Timing, tick) : note.Timing,
                });
            }

            _leftHold = judge.LeftHold;
            _rightHold = judge.RightHold;

            _missedHolds.RemoveAll(hold => GetPosition(hold.Note.EndTiming.Value, tick) < -MaxDisplayDistance);
        }

        private static void UpdateNotes(TimingJudge judge, double tick)
        {
            _notes.Clear();
            foreach (var hold in _missedHolds)
            {
                _notes.Add(CreateHold(hold.Note, GetPosition(hold.StartTiming, tick), tick, isMissed: true));
            }

            AddActiveHold(judge.LeftHold, tick);
            AddActiveHold(judge.RightHold, tick);

            foreach (var note in judge.PendingNotes)
            {
                var position = GetPosition(note.Timing, tick);
                if (position > MaxDisplayDistance)
                {
                    break;
                }

                _notes.Add(note.Duration.HasValue
                    ? CreateHold(note, position, tick)
                    : new DisplayedNote(note.Stick, note.Pane, (float)position));
            }
        }

        private static void AddActiveHold(TimingJudge.PendingNote? hold, double tick)
        {
            if (hold is { } note)
            {
                // The start stays on the judgement line while the note is held
                var position = Math.Max(GetPosition(note.Timing, tick), 0);
                _notes.Add(CreateHold(note, position, tick, holding: true));
            }
        }

        private static DisplayedNote CreateHold(TimingJudge.PendingNote note, double startPosition, double tick,
            bool holding = false, bool isMissed = false)
        {
            var endPosition = Math.Max(GetPosition(note.EndTiming.Value, tick), startPosition);
            return new DisplayedNote(note.Stick, note.Pane, (float)startPosition, (float)endPosition, holding,
                isMissed);
        }

        private static void UpdateHitNotes(TimingJudge judge, double tick)
        {
            foreach (var note in judge.CompletedNotes)
            {
                // A hold note ends on the judgement line
                var position = note.Duration.HasValue ? 0 : GetPosition(note.Timing, tick);
                _hitNotes.Add(new HitNote
                {
                    Note = new DisplayedNote(note.Stick, note.Pane, (float)position),
                    Tick = tick,
                });
            }

            _hitNotes.RemoveAll(note => tick - note.Tick >= HitNoteDisplayDuration);

            _displayedHitNotes.Clear();
            foreach (var note in _hitNotes)
            {
                var progress = (float)((tick - note.Tick) / HitNoteDisplayDuration);
                _displayedHitNotes.Add(new DisplayedHitNote(note.Note, progress));
            }
        }

        private static void UpdateBeatGuidelines(double tick)
        {
            _beatGuidelines.Clear();
            if (_bpm <= 0)
            {
                return;
            }

            var beatDuration = 60000 / _bpm;
            for (var beat = (long)Math.Ceiling(Math.Max(tick, 0) / beatDuration); ; beat++)
            {
                var position = GetPosition(beat * beatDuration, tick);
                if (position > MaxDisplayDistance)
                {
                    break;
                }

                _beatGuidelines.Add(new DisplayedBeatGuideline((float)position, beat % 2 == 0));
            }
        }

        private static double GetPosition(double timing, double tick)
        {
            return (timing - tick) * _bpm * DistancePerBeat / 60000;
        }
    }
}
