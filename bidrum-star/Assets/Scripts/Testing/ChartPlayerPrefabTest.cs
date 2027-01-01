using BidrumStar.Playing;
using BidrumStar.Songs;
using UnityEngine;

namespace BidrumStar.Testing
{
    /// <summary>Plays a test chart with the keyboard, and restarts it forever.</summary>
    public class ChartPlayerPrefabTest : MonoBehaviour
    {
        [SerializeField] private TextAsset songJson;
        [Tooltip("The level of the chart to play")]
        [SerializeField] private int chartLevel = 1;
        [Tooltip("Time before the song starts, in seconds")]
        [SerializeField] private float leadIn = 2;

        private SongPlayer _songPlayer;

        private void Start()
        {
            _songPlayer = new SongPlayer(SongJsonParser.Parse(songJson.text));
            _songPlayer.Start(chartLevel, GameContext.ChartPlaySettings, leadIn);
        }

        private void Update()
        {
            _songPlayer.ProcessTick();
            if (_songPlayer.IsSongFinished)
            {
                _songPlayer.Start(chartLevel, GameContext.ChartPlaySettings, leadIn);
            }
        }

        private void OnDestroy()
        {
            _songPlayer?.Dispose();
        }
    }
}
