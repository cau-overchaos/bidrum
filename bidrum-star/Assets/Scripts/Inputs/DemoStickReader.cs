using System.Collections.Generic;
using System.Linq;
using BidrumStar.Songs;

namespace BidrumStar.Inputs
{
    /// <summary>Gives the stick inputs which hit every note of a chart perfectly.</summary>
    public sealed class DemoStickReader
    {
        /// <summary>How long a stick touches the pane to hit a normal note, in milliseconds.</summary>
        private const double TouchDuration = 120;

        private readonly Stick _leftStick;
        private readonly Stick _rightStick;

        /// <param name="chart">The chart to play.</param>
        /// <param name="rush">The playback speed of the song.</param>
        public DemoStickReader(ChartData chart, double rush = 1)
        {
            _leftStick = new Stick(chart, StickType.LeftStick, rush);
            _rightStick = new Stick(chart, StickType.RightStick, rush);
        }

        /// <summary>Reads the current input. Call this once every tick, because a keydown is given only once.</summary>
        /// <param name="tick">The current position of the chart in milliseconds.</param>
        public (StickInput? LeftStick, StickInput? RightStick) Read(double tick)
        {
            return (_leftStick.Read(tick), _rightStick.Read(tick));
        }

        private sealed class Stick
        {
            private readonly Queue<(PaneType Pane, double Start, double End)> _touches;
            private (PaneType Pane, double Start, double End)? _current;

            public Stick(ChartData chart, StickType stick, double rush)
            {
                _touches = new Queue<(PaneType, double, double)>(chart.Chunks
                    .Where(chunk => chunk.Note?.StickType == stick && chunk.Timing.HasValue)
                    .OrderBy(chunk => chunk.Timing.Value)
                    .Select(chunk => (
                        chunk.Note.PaneType,
                        chunk.Timing.Value / rush,
                        (chunk.Timing.Value + (chunk.Note.Duration ?? 0)) / rush + TouchDuration)));
            }

            public StickInput? Read(double tick)
            {
                // A stick can hit only one note in a tick, so the next one waits for the next tick.
                // It's still perfect, because it's judged by when the touch started.
                if (_touches.TryPeek(out var next) && next.Start <= tick)
                {
                    _current = _touches.Dequeue();
                    return new StickInput(StickInputType.KeyDown, next.Pane, next.Start);
                }

                return _current is { } touch && tick <= touch.End
                    ? new StickInput(StickInputType.KeyPress, touch.Pane, touch.Start)
                    : null;
            }
        }
    }
}
