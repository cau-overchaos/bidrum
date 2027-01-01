using System;
using System.IO;
using System.Linq;
using BidrumStar.Songs;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BidrumStar.Playing
{
    /// <summary>
    /// Plays the chart selected in <see cref="GameContext"/>. When the song is finished, it finishes the stage and goes
    /// to the result. If the chart can't be played, it goes back to the song selection without using up the stage.
    /// </summary>
    public class SongChartPlayer : MonoBehaviour
    {
        [Tooltip("Time before the song starts, in seconds")]
        [SerializeField] private float leadIn = 2;

        private SongData _song;
        private SongPlayer _songPlayer;

        private void Start()
        {
            var songId = GameContext.CurrentlyPlayingSongId;
            if (songId == null)
            {
                Debug.LogWarning("No song is selected.");
                LoadScene(SceneNames.SongSelection);
                return;
            }

            try
            {
                _song = SongDataLoader.LoadById(songId);
                _songPlayer = new SongPlayer(_song);
                _songPlayer.Start(GameContext.CurrentlyPlayingSongChartLevel, GameContext.ChartPlaySettings, leadIn);
            }
            catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException
                                          or ArgumentException)
            {
                Debug.LogError($"Failed to play the song: {songId}\n{e.Message}");
                LoadScene(SceneNames.SongSelection);
            }
        }

        private void Update()
        {
            _songPlayer.ProcessTick();
            if (_songPlayer.IsSongFinished)
            {
                Finish();
            }
        }

        private void OnDestroy()
        {
            _songPlayer?.Dispose();
        }

        private void Finish()
        {
            var chart = _song.Charts.First(chart => chart.Level == GameContext.CurrentlyPlayingSongChartLevel);
            GameContext.FinishStage(new PlayedChart(_song, chart, _songPlayer.GetGameResult()));
            LoadScene(SceneNames.SongChartResult);
        }

        private void LoadScene(string sceneName)
        {
            enabled = false; // The scene is changed in the next frame
            SceneManager.LoadScene(sceneName);
        }
    }
}
