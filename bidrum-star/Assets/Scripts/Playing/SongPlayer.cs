using System;
using System.Collections.Generic;
using System.Linq;
using BidrumStar.Inputs;
using BidrumStar.Judgement;
using BidrumStar.Songs;
using UnityEngine;

namespace BidrumStar.Playing
{
    /// <summary>
    /// Plays a song: plays the music, reads the sticks, judges the notes and displays them on
    /// <see cref="ChartPlayer"/>. The notes can also be hit automatically.
    /// Call <see cref="Start"/>, and then <see cref="ProcessTick"/> every frame.
    /// Dispose it when it's not used anymore.
    /// </summary>
    public sealed class SongPlayer : IDisposable
    {
        /// <summary>Time to show the last judgement before the song is finished, in milliseconds.</summary>
        private const double EndDelay = 2000;

        private readonly Dictionary<int, ChartData> _charts = new();
        private readonly string _backgroundVideoUrl;
        private readonly string _coverImageUrl;
        private readonly SongMusic _music; // Null if there's no music
        private readonly KeyboardStickReader _stickReader; // Null if it's played automatically

        private DemoStickReader _demoStickReader; // Null if the player should hit the notes
        private SongPlayerDataPresenter _presenter;
        private double _leadIn;
        private double _startTime;
        private double _endTick;
        private bool _isLoading;

        // The time since the song started, which isn't affected by the rush.
        // The same clock as the key presses, so that they're judged accurately.
        private double Tick => (Time.realtimeSinceStartupAsDouble - _startTime) * 1000;

        /// <summary>Whether the music is over, and the judgement of the last note was shown for a while.</summary>
        public bool IsSongFinished { get; private set; }

        /// <param name="song">The song to play.</param>
        /// <param name="isAutoplay">Whether the notes are hit automatically, instead of by the player.</param>
        /// <exception cref="ArgumentException">Two or more charts have the same level.</exception>
        public SongPlayer(SongData song, bool isAutoplay = false)
        {
            foreach (var chart in song.Charts)
            {
                if (!_charts.TryAdd(chart.Level, chart))
                {
                    throw new ArgumentException(
                        $"The song \"{song.Title}\" has two or more charts of level {chart.Level}.", nameof(song));
                }
            }

            _backgroundVideoUrl = song.BackgroundVideoUrl;
            _coverImageUrl = song.CoverImageUrl;
            _music = song.MusicUrl != null ? new SongMusic(song.MusicUrl) : null;
            _stickReader = isAutoplay ? null : new KeyboardStickReader();
        }

        /// <summary>
        /// Starts the song from the beginning. It can be called again to restart it or to play another chart.
        /// </summary>
        /// <param name="chartLevel">The <see cref="ChartData.Level"/> of the chart to play.</param>
        /// <param name="settings">How to play the chart.</param>
        /// <param name="leadIn">
        /// Time before the song starts, in seconds. It begins after the music and the video are loaded.
        /// </param>
        /// <exception cref="ArgumentException">There's no chart of the level.</exception>
        public void Start(int chartLevel, ChartPlaySettings settings, double leadIn = 2)
        {
            if (!_charts.TryGetValue(chartLevel, out var chart))
            {
                throw new ArgumentException($"There's no chart of level {chartLevel}.", nameof(chartLevel));
            }

            _leadIn = leadIn;
            _startTime = Time.realtimeSinceStartupAsDouble + leadIn;
            _endTick = EndDelay + chart.Chunks
                .Select(chunk => (chunk.Timing ?? 0) + (chunk.Note?.Duration ?? 0))
                .DefaultIfEmpty()
                .Max() / settings.Rush;
            _isLoading = true;
            IsSongFinished = false;
            _music?.Stop(settings.Rush);
            _stickReader?.Read(0); // Drop the keys pressed before the start
            _demoStickReader = _stickReader == null ? new DemoStickReader(chart, settings.Rush) : null;

            // A presenter plays its chart only once
            _presenter = new SongPlayerDataPresenter(chart, _backgroundVideoUrl, _coverImageUrl, settings);
            _presenter.Process(null, null, -leadIn * 1000); // To display the chart from this frame
            ChartPlayerController.SetDataPresenter(_presenter);
        }

        /// <summary>Reads the input, judges the notes and updates what to display. Call this every frame.</summary>
        /// <exception cref="InvalidOperationException">The song isn't started.</exception>
        public void ProcessTick()
        {
            ThrowIfNotStarted();
            if (_isLoading)
            {
                // Don't let the time go until the music and the video are loaded
                _startTime = Time.realtimeSinceStartupAsDouble + _leadIn;
                _isLoading = !ChartPlayerController.IsVideoLoaded || _music is { IsLoaded: false };
            }

            var tick = Tick;
            _music?.Synchronize(tick / 1000);
            var (leftStick, rightStick) = _demoStickReader?.Read(tick) ?? _stickReader.Read(tick);
            ChartPlayerController.SetStickInput(leftStick, rightStick);
            _presenter.Process(leftStick, rightStick, tick);
            IsSongFinished = tick >= _endTick && (_music == null || tick >= _music.Length * 1000);
        }

        /// <summary>Creates a snapshot of the result so far.</summary>
        /// <exception cref="InvalidOperationException">The song isn't started.</exception>
        public ChartGameResult GetGameResult()
        {
            ThrowIfNotStarted();
            return _presenter.GetGameResult();
        }

        public void Dispose()
        {
            _music?.Dispose();
            _stickReader?.Dispose();
            ChartPlayerController.SetStickInput(null, null);
            ChartPlayerController.SetDataPresenter(null);
        }

        private void ThrowIfNotStarted()
        {
            if (_presenter == null)
            {
                throw new InvalidOperationException("The song isn't started.");
            }
        }
    }
}
