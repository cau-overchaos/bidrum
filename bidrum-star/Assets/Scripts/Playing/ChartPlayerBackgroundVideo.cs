using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace BidrumStar.Playing
{
    /// <summary>Plays the background video (BGA) in sync with the time that the presenter gives.</summary>
    [RequireComponent(typeof(VideoPlayer), typeof(RawImage), typeof(AspectRatioFitter))]
    public class ChartPlayerBackgroundVideo : MonoBehaviour
    {
        // In seconds
        /// <summary>A smaller gap is closed by changing the playback speed, otherwise by seeking.</summary>
        private const double MaxGap = 0.2;

        /// <summary>
        /// How long it takes to close most of a gap. The given time jitters a little, so it shouldn't be too short.
        /// </summary>
        private const double GapClosingDuration = 0.1;

        /// <summary>The clock is still the old one for a while after a seek, so don't seek again soon.</summary>
        private const float SeekInterval = 1;

        // Relative to the speed that the presenter gives
        private const float MinSpeed = 0.5f;
        private const float MaxSpeed = 1.5f;

        private VideoPlayer _player;
        private RawImage _image;
        private AspectRatioFitter _fitter;
        private string _url;
        private double _lastTime;
        private float _lastSeekTime;
        private bool _isStarted;
        private bool _hasFailed;

        private void Awake()
        {
            _image = GetComponent<RawImage>();
            _image.enabled = false;
            _fitter = GetComponent<AspectRatioFitter>();

            _player = GetComponent<VideoPlayer>();
            _player.playOnAwake = false;
            _player.isLooping = false;
            _player.skipOnDrop = true;
            _player.source = VideoSource.Url;
            _player.renderMode = VideoRenderMode.APIOnly;
            _player.audioOutputMode = VideoAudioOutputMode.None; // The song has its own audio
            _player.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
            _player.errorReceived += (_, message) =>
            {
                _hasFailed = true;
                Debug.LogError($"Failed to play the background video: {message}", this);
            };
        }

        private void OnDisable()
        {
            // The player forgets the video when it's disabled, so load it again next time
            Load(null);
            _image.enabled = false;
        }

        /// <summary>Whether the current video can't be played.</summary>
        public bool HasFailed => _hasFailed;

        /// <summary>Whether the video can start without a delay. It's also true if the video can't be played.</summary>
        public bool IsLoaded(DisplayedBackgroundVideo video)
        {
            return _url == video.Url && (_hasFailed || (_player.isPrepared && !_isStarted));
        }

        /// <summary>Call this every frame.</summary>
        /// <param name="video">The video to display, or null to display nothing.</param>
        public void Render(DisplayedBackgroundVideo? video)
        {
            var url = video?.Url;
            var time = video?.Time ?? 0;

            // It's also rewound when the song is restarted
            if (_url != url || (_isStarted && time < 0))
            {
                Load(url);
            }

            if (url != null && _player.isPrepared && !_hasFailed)
            {
                Synchronize(time, (float)video.Value.Speed);
                _image.texture = _player.texture;
                _fitter.aspectRatio = (float)_player.width / _player.height;
            }

            _lastTime = time;
            _image.enabled = _isStarted && !_hasFailed && _player.isPrepared && _player.frame >= 0;
        }

        private void Load(string url)
        {
            _player.Stop();
            _url = url;
            _isStarted = false;
            _hasFailed = false;
            _lastSeekTime = float.NegativeInfinity;
            if (url != null)
            {
                _player.url = url;
                _player.Prepare();
            }
        }

        private void Synchronize(double time, float speed)
        {
            // The time stops when the game is paused. After the end, the last frame remains.
            // Start at the frame closest to zero, not at the first one after it.
            var shouldPlay = time >= -Time.unscaledDeltaTime / 2 && time < _player.length && time > _lastTime;
            if (!shouldPlay)
            {
                if (_player.isPlaying)
                {
                    _player.Pause();
                }

                return;
            }

            if (!_player.isPlaying)
            {
                _player.Play();
                _isStarted = true;
            }

            // VideoPlayer.time is the time of the displayed frame, which is always a bit behind the clock
            var gap = time - _player.clockTime;
            if (Math.Abs(gap) <= MaxGap)
            {
                _player.playbackSpeed = speed * Mathf.Clamp((float)(1 + gap / GapClosingDuration), MinSpeed, MaxSpeed);
            }
            else if (Time.unscaledTime - _lastSeekTime > SeekInterval)
            {
                _player.playbackSpeed = speed;
                _player.time = Math.Max(time, 0);
                _lastSeekTime = Time.unscaledTime;
            }
        }
    }
}
