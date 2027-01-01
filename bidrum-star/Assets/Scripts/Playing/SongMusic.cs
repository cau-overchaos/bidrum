using System;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using Object = UnityEngine.Object;

namespace BidrumStar.Playing
{
    /// <summary>
    /// Loads a music file and plays it in sync with the song. Dispose it when it's not used anymore.
    /// </summary>
    internal sealed class SongMusic : IDisposable
    {
        // In seconds
        /// <summary>The music is scheduled this long before its start, so that it starts at the exact time.</summary>
        private const double ScheduleAhead = 0.5;

        /// <summary>
        /// The music is moved if it's farther than this from the song, e.g. after the game was suspended.
        /// The position of the music is updated only once per audio buffer, so it shouldn't be too short.
        /// </summary>
        private const double MaxGap = 0.1;

        private readonly string _url;
        private readonly UnityWebRequest _request;
        private readonly AudioSource _source;
        private double _dspOffset;
        private bool _isScheduled;
        private bool _isLoadFinished;
        private double _rush = 1;

        /// <summary>Whether the music can start without a delay. It's also true if the music can't be played.</summary>
        public bool IsLoaded
        {
            get
            {
                if (!_isLoadFinished && _request.isDone)
                {
                    _isLoadFinished = true;
                    FinishLoading();
                }

                return _isLoadFinished;
            }
        }

        /// <summary>
        /// How long it takes to play the music in seconds. It's 0 if the music isn't loaded or can't be played.
        /// </summary>
        public double Length => _source.clip != null ? _source.clip.samples / SamplesPerSecond : 0;

        private double SamplesPerSecond => _source.clip.frequency * _rush;

        /// <param name="url">The file path or URL.</param>
        public SongMusic(string url)
        {
            _url = url;
            _source = new GameObject(nameof(SongMusic)).AddComponent<AudioSource>();
            _source.playOnAwake = false;

            // Special characters in a file path should be escaped
            _request = UnityWebRequestMultimedia.GetAudioClip(new Uri(url), GetAudioType(url));
            _request.SendWebRequest();
        }

        /// <summary>Stops the music, so that it can be played from the beginning again.</summary>
        /// <param name="rush">The playback speed from now on. The pitch is also changed by it.</param>
        public void Stop(double rush)
        {
            _source.Stop();
            _source.pitch = (float)rush;
            _rush = rush;
            _isScheduled = false;
            _dspOffset = double.NegativeInfinity;
        }

        /// <summary>Starts the music when the time comes, and keeps it in sync. Call this every frame.</summary>
        /// <param name="time">The time since the song started in seconds. It's negative before the start.</param>
        public void Synchronize(double time)
        {
            if (_source.clip == null || time >= Length)
            {
                return;
            }

            // dspTime is updated only once per audio buffer, so the largest difference is the most accurate one
            _dspOffset = Math.Max(_dspOffset, AudioSettings.dspTime - time);

            if (!_isScheduled)
            {
                if (time >= -ScheduleAhead)
                {
                    _source.timeSamples = 0;
                    _source.PlayScheduled(Math.Max(_dspOffset, 0));
                    _isScheduled = true;
                }

                return;
            }

            // The position isn't reliable around the start and the end
            if (time < MaxGap || time > Length - MaxGap)
            {
                return;
            }

            var position = _source.timeSamples / SamplesPerSecond;
            if (Math.Abs(time - position) > MaxGap)
            {
                if (!_source.isPlaying)
                {
                    _source.Play();
                }

                _source.timeSamples = Math.Min((int)(time * SamplesPerSecond), _source.clip.samples - 1);
            }
        }

        public void Dispose()
        {
            _request.Dispose();
            if (_source != null)
            {
                Object.Destroy(_source.clip);
                Object.Destroy(_source.gameObject);
            }
        }

        private void FinishLoading()
        {
            if (_request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Failed to load the music: {_url}\n{_request.error}");
                return;
            }

            var clip = DownloadHandlerAudioClip.GetContent(_request);
            if (clip == null || clip.samples == 0)
            {
                Debug.LogError($"Failed to load the music, because its format isn't supported: {_url}");
                return;
            }

            _source.clip = clip;
        }

        private static AudioType GetAudioType(string url)
        {
            return Path.GetExtension(url).ToLowerInvariant() switch
            {
                ".ogg" => AudioType.OGGVORBIS,
                ".mp3" => AudioType.MPEG,
                ".wav" => AudioType.WAV,
                _ => AudioType.UNKNOWN,
            };
        }
    }
}
