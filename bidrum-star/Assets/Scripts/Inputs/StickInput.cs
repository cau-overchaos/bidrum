using BidrumStar.Songs;

namespace BidrumStar.Inputs
{
    public enum StickInputType
    {
        /// <summary>The stick started touching the pane. It's given only once per touch.</summary>
        KeyDown,

        /// <summary>The stick is still touching the pane since before.</summary>
        KeyPress,
    }

    /// <summary>
    /// A touch of a stick on a pane. There's no type for releasing: a stick touching nothing is a null input.
    /// </summary>
    public readonly struct StickInput
    {
        public StickInputType Type { get; }
        public PaneType Pane { get; }

        /// <summary>When the touch started, as a position of the song in milliseconds.</summary>
        public double StartAt { get; }

        public StickInput(StickInputType type, PaneType pane, double startAt)
        {
            Type = type;
            Pane = pane;
            StartAt = startAt;
        }
    }
}
