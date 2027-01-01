using BidrumStar.Inputs;
using BidrumStar.Songs;

namespace BidrumStar.Tutorial
{
    /// <summary>Gives the stick inputs which hit every note of a chart perfectly.</summary>
    public sealed class DemoStickReader
    {
        /// <summary>How long a stick touches the pane to hit a normal note, in milliseconds.</summary>
        private const double TouchDuration = 120;

        private readonly ChartData _chart;
        private double _lastTick = double.NegativeInfinity;

        public DemoStickReader(ChartData chart)
        {
            _chart = chart;
        }

        /// <summary>Reads the current input. Call this once every tick, because a keydown is given only once.</summary>
        /// <param name="tick">The current position of the chart in milliseconds.</param>
        public (StickInput? LeftStick, StickInput? RightStick) Read(double tick)
        {
            var input = (ReadStick(StickType.LeftStick, tick), ReadStick(StickType.RightStick, tick));
            _lastTick = tick;
            return input;
        }

        private StickInput? ReadStick(StickType stick, double tick)
        {
            StickInput? input = null;
            foreach (var chunk in _chart.Chunks)
            {
                if (chunk.Note == null || chunk.Note.StickType != stick || chunk.Timing is not { } timing)
                {
                    continue;
                }

                if (_lastTick < timing && timing <= tick)
                {
                    return new StickInput(StickInputType.KeyDown, chunk.Note.PaneType, timing);
                }

                if (timing <= tick && tick <= timing + (chunk.Note.Duration ?? 0) + TouchDuration)
                {
                    input = new StickInput(StickInputType.KeyPress, chunk.Note.PaneType, timing);
                }
            }

            return input;
        }
    }
}
