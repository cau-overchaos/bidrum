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

        public static int StagesLeft { get; set; }

        /// <summary>The <see cref="Songs.SongData.Id"/> of the song to play, or null if no song is selected.</summary>
        public static string CurrentlyPlayingSongId { get; set; }

        /// <summary>The <see cref="Songs.ChartData.Level"/> of the chart to play.</summary>
        public static int CurrentlyPlayingSongChartLevel { get; set; }

        // Static values survive between plays in the Editor when the domain reload is disabled
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            StagesLeft = StageMax;
            CurrentlyPlayingSongId = null;
            CurrentlyPlayingSongChartLevel = 0;
        }
    }
}
