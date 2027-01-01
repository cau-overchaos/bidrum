using System;
using BidrumStar.Playing;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace BidrumStar
{
    /// <summary>The state of the current game, which is shared between the scenes.</summary>
    [NoAutoStaticsCleanup] // Reset() does it
    public static class GameContext
    {
        /// <summary>The number of songs which can be played in a game.</summary>
        public const int StageMax = 3;

        /// <summary>The number of songs which can still be played, including the one being played.</summary>
        public static int StagesLeft { get; private set; }

        /// <summary>The stage being selected or played, from 1 to <see cref="StageMax"/>.</summary>
        public static int CurrentStage => Math.Min(StageMax - StagesLeft + 1, StageMax);

        /// <summary>The <see cref="Songs.SongData.Id"/> of the song to play, or null if no song is selected.</summary>
        public static string CurrentlyPlayingSongId { get; set; }

        /// <summary>The <see cref="Songs.ChartData.Level"/> of the chart to play.</summary>
        public static int CurrentlyPlayingSongChartLevel { get; set; }

        /// <summary>How to play the charts, which is kept until the game is over.</summary>
        public static ChartPlaySettings ChartPlaySettings { get; private set; } = new();

        /// <summary>The chart of the last finished stage, or null if no stage is finished yet.</summary>
        public static PlayedChart LastPlayedChart { get; private set; }

        /// <summary>Starts a new game.</summary>
        // Static values survive between plays in the Editor when the domain reload is disabled
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset()
        {
            StagesLeft = StageMax;
            CurrentlyPlayingSongId = null;
            CurrentlyPlayingSongChartLevel = 0;
            LastPlayedChart = null;
            ChartPlaySettings = new ChartPlaySettings();
        }

        /// <summary>Uses up a stage and keeps its result.</summary>
        public static void FinishStage(PlayedChart playedChart)
        {
            StagesLeft = Math.Max(StagesLeft - 1, 0);
            LastPlayedChart = playedChart;
        }
    }
}
