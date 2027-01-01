using BidrumStar.Judgement;
using BidrumStar.Songs;

namespace BidrumStar.Playing
{
    // Positions are distances from the judgement line, in units of the note width.
    // 0 is on the line, positive is before the line and negative is after the line.
    // displayProgress goes from 0.0 (just appeared) to 1.0 (about to disappear).

    public readonly struct DisplayedNote
    {
        public StickType StickType { get; }
        public PaneType PaneType { get; }
        public float StartPosition { get; }

        /// <summary>Null if it's not a hold note.</summary>
        public float? EndPosition { get; }

        /// <summary>Whether the note is being held now, or null if it's not a hold note.</summary>
        public bool? Holding { get; }

        /// <summary>Whether it's a hold note which was released early or never hit.</summary>
        public bool IsMissed { get; }

        /// <summary>Whether the other stick has a note which starts at the same timing.</summary>
        public bool IsSimultaneous { get; }

        public DisplayedNote(StickType stickType, PaneType paneType, float startPosition,
            float? endPosition = null, bool? holding = null, bool isMissed = false,
            bool isSimultaneous = false)
        {
            StickType = stickType;
            PaneType = paneType;
            StartPosition = startPosition;
            EndPosition = endPosition;
            Holding = holding;
            IsMissed = isMissed;
            IsSimultaneous = isSimultaneous;
        }
    }

    /// <summary>A note that is just hit, or held until the end, and is fading out.</summary>
    public readonly struct DisplayedHitNote
    {
        public DisplayedNote Note { get; }
        public float DisplayProgress { get; }

        public DisplayedHitNote(DisplayedNote note, float displayProgress)
        {
            Note = note;
            DisplayProgress = displayProgress;
        }
    }

    public readonly struct DisplayedAccuracy
    {
        public HitAccuracy Accuracy { get; }
        public float DisplayProgress { get; }

        public DisplayedAccuracy(HitAccuracy accuracy, float displayProgress)
        {
            Accuracy = accuracy;
            DisplayProgress = displayProgress;
        }
    }

    public readonly struct DisplayedCombo
    {
        public int Combo { get; }
        public float DisplayProgress { get; }

        public DisplayedCombo(int combo, float displayProgress)
        {
            Combo = combo;
            DisplayProgress = displayProgress;
        }
    }

    public readonly struct DisplayedBeatGuideline
    {
        public float Position { get; }
        public bool IsEvenBeat { get; }

        public DisplayedBeatGuideline(float position, bool isEvenBeat)
        {
            Position = position;
            IsEvenBeat = isEvenBeat;
        }
    }

    /// <summary>A beat whose background is lighter, so that the beats look alternating.</summary>
    public readonly struct DisplayedBeatBand
    {
        public float StartPosition { get; }
        public float EndPosition { get; }

        public DisplayedBeatBand(float startPosition, float endPosition)
        {
            StartPosition = startPosition;
            EndPosition = endPosition;
        }
    }

    /// <summary>A background video (BGA) and its current position.</summary>
    public readonly struct DisplayedBackgroundVideo
    {
        /// <summary>The file path or URL.</summary>
        public string Url { get; }

        /// <summary>The position in seconds. If it's negative, the video is loaded but not displayed yet.</summary>
        public double Time { get; }

        /// <summary>How fast the time goes, e.g. 1.5 if the song is played 1.5 times as fast.</summary>
        public double Speed { get; }

        public DisplayedBackgroundVideo(string url, double time, double speed = 1)
        {
            Url = url;
            Time = time;
            Speed = speed;
        }
    }
}
