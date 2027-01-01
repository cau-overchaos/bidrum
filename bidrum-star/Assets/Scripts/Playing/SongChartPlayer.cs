using System;
using System.IO;
using BidrumStar.Songs;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BidrumStar.Playing
{
    /// <summary>
    /// Plays the chart selected in <see cref="GameContext"/>, and goes to the next scene when the song is finished.
    /// </summary>
    public class SongChartPlayer : MonoBehaviour
    {
        // TODO: Go to the SongChartResult scene when it's added
        private const string NextSceneName = "SongSelection";

        [Tooltip("Time before the song starts, in seconds")]
        [SerializeField] private float leadIn = 2;

        private SongPlayer _songPlayer;

        private void Start()
        {
            var songId = GameContext.CurrentlyPlayingSongId;
            if (songId == null)
            {
                Debug.LogWarning("No song is selected.");
                Finish();
                return;
            }

            try
            {
                _songPlayer = new SongPlayer(SongDataLoader.LoadById(songId));
                _songPlayer.Start(GameContext.CurrentlyPlayingSongChartLevel, leadIn);
            }
            catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException
                                          or ArgumentException)
            {
                Debug.LogError($"Failed to play the song: {songId}\n{e.Message}");
                Finish();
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
            enabled = false; // The scene is changed in the next frame
            SceneManager.LoadScene(NextSceneName);
        }
    }
}
