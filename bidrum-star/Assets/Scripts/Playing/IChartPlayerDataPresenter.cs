using System.Collections.Generic;

namespace BidrumStar.Playing
{
    /// <summary>
    /// Determines what the chart player displays, e.g. for a song or a tutorial.
    /// Pass it to <see cref="ChartPlayerController.SetDataPresenter"/>, and it's read every frame.
    /// </summary>
    public interface IChartPlayerDataPresenter
    {
        /// <summary>Notes to display, including the holds that are being held or missed.</summary>
        IReadOnlyList<DisplayedNote> Notes { get; }

        /// <summary>Notes that are just hit, or held until the end, and are fading out.</summary>
        IReadOnlyList<DisplayedHitNote> HitNotes { get; }

        IReadOnlyList<DisplayedBeatGuideline> BeatGuidelines { get; }
        IReadOnlyList<DisplayedBeatBand> BeatBands { get; }

        /// <summary>Null if there's no accuracy to display.</summary>
        DisplayedAccuracy? Accuracy { get; }

        /// <summary>Null if there's no combo to display.</summary>
        DisplayedCombo? Combo { get; }

        int Health { get; }
        int MaxHealth { get; }

        /// <summary>Null if there's no background video.</summary>
        DisplayedBackgroundVideo? BackgroundVideo { get; }

        /// <summary>
        /// The file path or URL of the image to display if there's no background video or it can't be played.
        /// Null if there's none.
        /// </summary>
        string CoverImageUrl { get; }

        /// <summary>Whether to darken the background video or the cover image.</summary>
        bool IsBackgroundDark { get; }
    }
}
