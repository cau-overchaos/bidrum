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
    /// Plays a song: reads the sticks, judges the notes and displays them on <see cref="ChartPlayer"/>.
    /// Call <see cref="Start"/>, and then <see cref="ProcessTick"/> every frame.
    /// Dispose it when it's not used anymore.
    /// </summary>
    public sealed class SongPlayer : IDisposable
    {
        /// <summary>Time to show the last judgement before the song is finished, in milliseconds.</summary>
        private const double EndDelay = 2000;

        private readonly Dictionary<int, ChartData> _charts = new();
        private readonly string _backgroundVideoUrl;
        private readonly KeyboardStickReader _stickReader;

        private SongPlayerDataPresenter _presenter;
        private double _leadIn;
        private double _startTime;
        private double _endTick;
        private bool _isLoading;

        // The same clock as the key presses, so that they're judged accurately
        private double Tick => (Time.realtimeSinceStartupAsDouble - _startTime) * 1000;

        /// <summary>Whether the last note is over, and its judgement was shown for a while.</summary>
        public bool IsSongFinished { get; private set; }

        /// <exception cref="ArgumentException">Two or more charts have the same level.</exception>
        public SongPlayer(SongData song)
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
            _stickReader = new KeyboardStickReader();
        }

        /// <summary>
        /// Starts the song from the beginning. It can be called again to restart it or to play another chart.
        /// </summary>
        /// <param name="chartLevel">The <see cref="ChartData.Level"/> of the chart to play.</param>
        /// <param name="leadIn">Time before the song starts, in seconds. It begins after the video is loaded.</param>
        /// <exception cref="ArgumentException">There's no chart of the level.</exception>
        public void Start(int chartLevel, double leadIn = 2)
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
                .Max();
            _isLoading = true;
            IsSongFinished = false;
            _stickReader.Read(0); // Drop the keys pressed before the start

            // A presenter plays its chart only once
            _presenter = new SongPlayerDataPresenter(chart, _backgroundVideoUrl);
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
                // Don't let the time go until the video is loaded
                _startTime = Time.realtimeSinceStartupAsDouble + _leadIn;
                _isLoading = !ChartPlayerController.IsVideoLoaded;
            }

            var tick = Tick;
            var (leftStick, rightStick) = _stickReader.Read(tick);
            ChartPlayerController.SetStickInput(leftStick, rightStick);
            _presenter.Process(leftStick, rightStick, tick);
            IsSongFinished = tick >= _endTick;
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
            _stickReader.Dispose();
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
