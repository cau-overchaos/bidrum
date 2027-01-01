using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace BidrumStar.Playing
{
    /// <summary>
    /// Gives <see cref="ChartPlayer"/> what to render, from the current <see cref="IChartPlayerDataPresenter"/>.
    /// Nothing is displayed if there's no presenter.
    /// </summary>
    [NoAutoStaticsCleanup] // Reset() does it
    public static class ChartPlayerController
    {
        private static IChartPlayerDataPresenter _dataPresenter;

        public static IReadOnlyList<DisplayedNote> Notes =>
            _dataPresenter?.Notes ?? Array.Empty<DisplayedNote>();

        public static IReadOnlyList<DisplayedHitNote> HitNotes =>
            _dataPresenter?.HitNotes ?? Array.Empty<DisplayedHitNote>();

        public static IReadOnlyList<DisplayedBeatGuideline> BeatGuidelines =>
            _dataPresenter?.BeatGuidelines ?? Array.Empty<DisplayedBeatGuideline>();

        public static DisplayedAccuracy? Accuracy => _dataPresenter?.Accuracy;
        public static DisplayedCombo? Combo => _dataPresenter?.Combo;
        public static int Health => _dataPresenter?.Health ?? 0;
        public static int MaxHealth => _dataPresenter?.MaxHealth ?? 0;
        public static DisplayedBackgroundVideo? BackgroundVideo => _dataPresenter?.BackgroundVideo;

        /// <param name="dataPresenter">The presenter to use from now on, or null to display nothing.</param>
        public static void SetDataPresenter(IChartPlayerDataPresenter dataPresenter)
        {
            _dataPresenter = dataPresenter;
        }

        // Static values survive between plays in the Editor when the domain reload is disabled
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            _dataPresenter = null;
        }
    }
}
