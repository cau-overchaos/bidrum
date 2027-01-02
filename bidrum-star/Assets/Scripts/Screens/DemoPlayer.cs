using System;
using System.Linq;
using BidrumStar.Playing;
using BidrumStar.Songs;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BidrumStar.Screens
{
    /// <summary>
    /// Plays a random chart automatically while it's active. It deactivates itself when the song is finished, or when
    /// there's no chart to play.
    /// </summary>
    public class DemoPlayer : MonoBehaviour
    {
        [Tooltip("Time before the song starts, in seconds")]
        [SerializeField] private float leadIn = 1;
        [Tooltip("The music of the scene. It's stopped during the demo, and then starts from the beginning.")]
        [SerializeField] private AudioSource backgroundMusic;

        private SongPlayer _songPlayer; // Null if there's no chart to play

        private void OnEnable()
        {
            backgroundMusic.Stop();

            // Every chart has the same chance, so a song with more charts is selected more often
            var charts = SongDataLoader.LoadAll()
                .SelectMany(song => song.Charts.Select(chart => (Song: song, chart.Level)))
                .ToList();
            if (charts.Count == 0)
            {
                return;
            }

            var (song, level) = charts[Random.Range(0, charts.Count)];
            try
            {
                _songPlayer = new SongPlayer(song, isAutoplay: true);
                _songPlayer.Start(level, new ChartPlaySettings(), leadIn);
            }
            catch (ArgumentException e)
            {
                Debug.LogError($"Failed to play the demo: {song.Id}\n{e.Message}", this);
            }
        }

        private void Update()
        {
            _songPlayer?.ProcessTick();
            if (_songPlayer == null || _songPlayer.IsSongFinished)
            {
                gameObject.SetActive(false);
            }
        }

        private void OnDisable()
        {
            _songPlayer?.Dispose();
            _songPlayer = null;

            // It may be already destroyed when the scene is changed
            if (backgroundMusic != null)
            {
                backgroundMusic.Play();
            }
        }
    }
}
