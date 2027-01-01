using System;
using System.Collections.Generic;
using BidrumStar.Inputs;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace BidrumStar.Playing
{
    /// <summary>
    /// Gives <see cref="ChartPlayer"/> what to render, from the current <see cref="IChartPlayerDataPresenter"/>.
    /// Nothing is displayed if there's no presenter.
    /// It also lets others use the chart player in the scene without a reference to it.
    /// </summary>
    [NoAutoStaticsCleanup] // Reset() does it
    public static class ChartPlayerController
    {
        private static IChartPlayerDataPresenter _dataPresenter;
        private static ChartPlayer _chartPlayer;

        public static IReadOnlyList<DisplayedNote> Notes =>
            _dataPresenter?.Notes ?? Array.Empty<DisplayedNote>();

        public static IReadOnlyList<DisplayedHitNote> HitNotes =>
            _dataPresenter?.HitNotes ?? Array.Empty<DisplayedHitNote>();

        public static IReadOnlyList<DisplayedBeatGuideline> BeatGuidelines =>
            _dataPresenter?.BeatGuidelines ?? Array.Empty<DisplayedBeatGuideline>();

        public static IReadOnlyList<DisplayedBeatBand> BeatBands =>
            _dataPresenter?.BeatBands ?? Array.Empty<DisplayedBeatBand>();

        public static DisplayedAccuracy? Accuracy => _dataPresenter?.Accuracy;
        public static DisplayedCombo? Combo => _dataPresenter?.Combo;
        public static int Health => _dataPresenter?.Health ?? 0;
        public static int MaxHealth => _dataPresenter?.MaxHealth ?? 0;
        public static DisplayedBackgroundVideo? BackgroundVideo => _dataPresenter?.BackgroundVideo;

        public static string CoverImageUrl => _dataPresenter?.CoverImageUrl;
        public static bool IsBackgroundDark => _dataPresenter?.IsBackgroundDark ?? false;

        /// <summary>See <see cref="ChartPlayer.IsVideoLoaded"/>. It's true if there's no chart player.</summary>
        public static bool IsVideoLoaded => _chartPlayer == null || _chartPlayer.IsVideoLoaded;

        /// <summary>See <see cref="ChartPlayer.SetStickInput"/>.</summary>
        public static void SetStickInput(StickInput? leftStick, StickInput? rightStick)
        {
            if (_chartPlayer != null)
            {
                _chartPlayer.SetStickInput(leftStick, rightStick);
            }
        }

        /// <param name="dataPresenter">The presenter to use from now on, or null to display nothing.</param>
        public static void SetDataPresenter(IChartPlayerDataPresenter dataPresenter)
        {
            _dataPresenter = dataPresenter;
        }

        /// <summary>The chart player calls this when it's enabled.</summary>
        internal static void Register(ChartPlayer chartPlayer)
        {
            _chartPlayer = chartPlayer;
        }

        /// <summary>The chart player calls this when it's disabled.</summary>
        internal static void Unregister(ChartPlayer chartPlayer)
        {
            if (_chartPlayer == chartPlayer)
            {
                _chartPlayer = null;
            }
        }

        // Static values survive between plays in the Editor when the domain reload is disabled
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            _dataPresenter = null;
            _chartPlayer = null;
        }
    }
}
