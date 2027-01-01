using System.Linq;
using BidrumStar.Inputs;
using BidrumStar.Playing;
using BidrumStar.Songs;
using UnityEngine;

namespace BidrumStar.Testing
{
    /// <summary>Plays a test level with the keyboard, and restarts it forever.</summary>
    public class LevelPlayerPrefabTest : MonoBehaviour
    {
        /// <summary>Time to show the last judgement before restarting, in milliseconds.</summary>
        private const double EndDelay = 2000;

        [SerializeField] private LevelPlayer levelPlayer;
        [Tooltip("Song JSON. Its first level is played.")]
        [SerializeField] private TextAsset songJson;
        [Tooltip("Time before the level starts, in seconds")]
        [SerializeField] private float leadIn = 2;

        private KeyboardStickReader _stickReader;
        private SongPlayerDataPresenter _presenter;
        private SongData _song;
        private LevelData _level;
        private double _endTick;
        private double _startTime;
        private bool _isLoading;

        // The same clock as the key presses, so that they're judged accurately
        private double Tick => (Time.realtimeSinceStartupAsDouble - _startTime) * 1000;

        private void Start()
        {
            _song = SongJsonParser.Parse(songJson.text);
            _level = _song.Levels[0];
            _endTick = _level.Chunks.Max(chunk => (chunk.Timing ?? 0) + (chunk.Note?.Duration ?? 0)) + EndDelay;
            _stickReader = new KeyboardStickReader();
            Restart();
        }

        private void Update()
        {
            if (Tick >= _endTick)
            {
                Restart();
            }

            if (_isLoading)
            {
                // Don't let the time go until the video is loaded
                _startTime = Time.realtimeSinceStartupAsDouble + leadIn;
                _isLoading = !levelPlayer.IsVideoLoaded;
            }

            var tick = Tick;
            var (leftStick, rightStick) = _stickReader.Read(tick);
            levelPlayer.SetStickInput(leftStick, rightStick);
            _presenter.Process(leftStick, rightStick, tick);
        }

        private void OnDestroy()
        {
            _stickReader?.Dispose();
            LevelPlayerController.SetDataPresenter(null);
        }

        private void Restart()
        {
            // A presenter plays its level only once
            _presenter = new SongPlayerDataPresenter(_level, _song.BackgroundVideoUrl);
            _startTime = Time.realtimeSinceStartupAsDouble + leadIn;
            LevelPlayerController.SetDataPresenter(_presenter);
            _isLoading = true;
        }
    }
}
