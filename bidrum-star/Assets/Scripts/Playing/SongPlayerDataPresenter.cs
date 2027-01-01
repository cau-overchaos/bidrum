using System;
using System.Collections.Generic;
using BidrumStar.Inputs;
using BidrumStar.Judgement;
using BidrumStar.Songs;

namespace BidrumStar.Playing
{
    /// <summary>
    /// Presents a chart played along with a song. Call <see cref="Process"/> every tick.
    /// </summary>
    public class SongPlayerDataPresenter : IChartPlayerDataPresenter
    {
        /// <summary>How far a note moves during one beat at speed 1, in units of the note width.</summary>
        private const double DistancePerBeat = 1.6;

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

        private readonly List<DisplayedNote> _notes = new();
        private readonly List<DisplayedHitNote> _displayedHitNotes = new();
        private readonly List<DisplayedBeatGuideline> _beatGuidelines = new();
        private readonly List<DisplayedBeatBand> _beatBands = new();
        private readonly List<HitNote> _hitNotes = new();
        private readonly List<MissedHold> _missedHolds = new();

        private readonly TimingJudge _judge;
        private readonly double _bpm; // Including the rush
        private readonly double _rush;
        private readonly double _velocity; // How far a note moves in a millisecond
        private readonly string _backgroundVideoUrl;
        private TimingJudge.PendingNote? _leftHold;
        private TimingJudge.PendingNote? _rightHold;
        private HitAccuracy? _lastAccuracy;
        private double _lastAccuracyTick;
        private int _lastCombo;
        private double _lastComboTick = double.NegativeInfinity;

        public IReadOnlyList<DisplayedNote> Notes => _notes;
        public IReadOnlyList<DisplayedHitNote> HitNotes => _displayedHitNotes;
        public IReadOnlyList<DisplayedBeatGuideline> BeatGuidelines => _beatGuidelines;
        public IReadOnlyList<DisplayedBeatBand> BeatBands => _beatBands;
        public DisplayedAccuracy? Accuracy { get; private set; }
        public DisplayedCombo? Combo { get; private set; }
        public int Health { get; private set; }
        public int MaxHealth => TimingJudge.DefaultHealth;
        public DisplayedBackgroundVideo? BackgroundVideo { get; private set; }
        public string CoverImageUrl { get; }
        public bool IsBackgroundDark { get; }

        /// <param name="chart">The chart to play.</param>
        /// <param name="backgroundVideoUrl">
        /// The video which starts with the song, or null if there's none. See <see cref="SongData.BackgroundVideoUrl"/>.
        /// </param>
        /// <param name="coverImageUrl">
        /// The image to display if there's no video, or null if there's none. See <see cref="SongData.CoverImageUrl"/>.
        /// </param>
        /// <param name="settings">How to play the chart, or null to use the default settings.</param>
        public SongPlayerDataPresenter(ChartData chart, string backgroundVideoUrl = null, string coverImageUrl = null,
            ChartPlaySettings settings = null)
        {
            settings ??= new ChartPlaySettings();
            _rush = settings.Rush;
            _judge = new TimingJudge(chart, _rush);
            _bpm = chart.Bpm * _rush;
            _velocity = (settings.Bpm ?? _bpm * settings.Speed.Value) * DistancePerBeat / 60000;
            IsBackgroundDark = settings.IsBgaDark;
            _backgroundVideoUrl = backgroundVideoUrl;
            CoverImageUrl = coverImageUrl;
            UpdateBackgroundVideo(double.NegativeInfinity); // To load it
            Health = MaxHealth;
        }

        /// <summary>Judges the notes and updates what to display.</summary>
        /// <param name="leftStick">The input of the left stick, or null if it touches nothing.</param>
        /// <param name="rightStick">The input of the right stick, or null if it touches nothing.</param>
        /// <param name="tick">
        /// The time since the song started in milliseconds. It's the real time, which isn't affected by the rush.
        /// </param>
        public JudgeResult Process(StickInput? leftStick, StickInput? rightStick, double tick)
        {
            var result = _judge.Process(leftStick, rightStick, tick);
            Health = result.CurrentHealth;

            UpdateAccuracyAndCombo(result, tick);
            UpdateMissedHolds(tick);
            UpdateNotes(tick);
            UpdateHitNotes(tick);
            UpdateBeatGuidelines(tick);
            UpdateBeatBands(tick);
            UpdateBackgroundVideo(tick);
            return result;
        }

        public ChartGameResult GetGameResult()
        {
            return _judge.GetGameResult();
        }

        private void UpdateAccuracyAndCombo(JudgeResult result, double tick)
        {
            if (result.Accuracy.HasValue)
            {
                _lastAccuracy = result.Accuracy;
                _lastAccuracyTick = tick;
            }

            // The combo also increases without an accuracy, when a hold note is completed
            if (result.Accuracy.HasValue || result.CurrentCombo != _lastCombo)
            {
                _lastCombo = result.CurrentCombo;
                _lastComboTick = tick;
            }

            var accuracyProgress = (float)((tick - _lastAccuracyTick) / AccuracyDisplayDuration);
            Accuracy = _lastAccuracy.HasValue && accuracyProgress <= 1
                ? new DisplayedAccuracy(_lastAccuracy.Value, accuracyProgress)
                : null;

            var comboProgress = (float)((tick - _lastComboTick) / AccuracyDisplayDuration);
            Combo = comboProgress <= 1 ? new DisplayedCombo(_lastCombo, comboProgress) : null;
        }

        private void UpdateMissedHolds(double tick)
        {
            foreach (var note in _judge.MissedHolds)
            {
                // The part that was already held is gone. A note that was never hit remains whole.
                var wasHeld = note.Equals(_leftHold) || note.Equals(_rightHold);
                _missedHolds.Add(new MissedHold
                {
                    Note = note,
                    StartTiming = wasHeld ? Math.Max(note.Timing, tick) : note.Timing,
                });
            }

            _leftHold = _judge.LeftHold;
            _rightHold = _judge.RightHold;

            _missedHolds.RemoveAll(hold => GetPosition(hold.Note.EndTiming.Value, tick) < -MaxDisplayDistance);
        }

        private void UpdateNotes(double tick)
        {
            _notes.Clear();
            foreach (var hold in _missedHolds)
            {
                _notes.Add(CreateHold(hold.Note, GetPosition(hold.StartTiming, tick), tick, isMissed: true));
            }

            AddActiveHold(_judge.LeftHold, tick);
            AddActiveHold(_judge.RightHold, tick);

            foreach (var note in _judge.PendingNotes)
            {
                var position = GetPosition(note.Timing, tick);
                if (position > MaxDisplayDistance)
                {
                    break;
                }

                _notes.Add(note.Duration.HasValue
                    ? CreateHold(note, position, tick)
                    : new DisplayedNote(note.Stick, note.Pane, (float)position,
                        isSimultaneous: note.IsSimultaneous));
            }
        }

        private void AddActiveHold(TimingJudge.PendingNote? hold, double tick)
        {
            if (hold is { } note)
            {
                // The start stays on the judgement line while the note is held
                var position = Math.Max(GetPosition(note.Timing, tick), 0);
                _notes.Add(CreateHold(note, position, tick, holding: true));
            }
        }

        private DisplayedNote CreateHold(TimingJudge.PendingNote note, double startPosition, double tick,
            bool holding = false, bool isMissed = false)
        {
            var endPosition = Math.Max(GetPosition(note.EndTiming.Value, tick), startPosition);
            return new DisplayedNote(note.Stick, note.Pane, (float)startPosition, (float)endPosition, holding,
                isMissed, note.IsSimultaneous);
        }

        private void UpdateHitNotes(double tick)
        {
            foreach (var note in _judge.CompletedNotes)
            {
                // A hold note ends on the judgement line
                var position = note.Duration.HasValue ? 0 : GetPosition(note.Timing, tick);
                _hitNotes.Add(new HitNote
                {
                    Note = new DisplayedNote(note.Stick, note.Pane, (float)position,
                        isSimultaneous: note.IsSimultaneous),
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

        private void UpdateBeatGuidelines(double tick)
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

        private void UpdateBeatBands(double tick)
        {
            _beatBands.Clear();
            if (_bpm <= 0)
            {
                return;
            }

            // Even beats are lighter. The last one that passed is included, because the lane goes on after the line.
            var beatDuration = 60000 / _bpm;
            var currentBeat = (long)Math.Floor(Math.Max(tick, 0) / beatDuration);
            for (var beat = Math.Max(currentBeat - currentBeat % 2 - 2, 0); ; beat += 2)
            {
                var position = GetPosition(beat * beatDuration, tick);
                if (position > MaxDisplayDistance)
                {
                    break;
                }

                _beatBands.Add(new DisplayedBeatBand((float)position, (float)(position + beatDuration * _velocity)));
            }
        }

        private void UpdateBackgroundVideo(double tick)
        {
            BackgroundVideo = _backgroundVideoUrl != null
                ? new DisplayedBackgroundVideo(_backgroundVideoUrl, tick * _rush / 1000, _rush)
                : null;
        }

        private double GetPosition(double timing, double tick)
        {
            return (timing - tick) * _velocity;
        }
    }
}
