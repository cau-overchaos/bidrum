using System;
using System.Collections.Generic;
using BidrumStar.Inputs;
using BidrumStar.Songs;

namespace BidrumStar.Selection
{
    public enum SongSelectionCommand
    {
        None,
        Left,
        Right,
        Confirm,
    }

    /// <summary>
    /// Converts stick hits into commands. It doesn't matter which stick hits the pane.
    /// <list type="bullet">
    /// <item>Left pane: left</item>
    /// <item>Right pane: right</item>
    /// <item>Both panes at once: confirm</item>
    /// </list>
    /// </summary>
    public sealed class SongSelectionInput
    {
        /// <summary>Two hits within this time are regarded as hitting both panes at once, in milliseconds.</summary>
        private const double BothPanesWindow = 100;

        /// <summary>The hits which aren't converted yet, from the earliest.</summary>
        private readonly List<StickInput> _hits = new();

        /// <summary>Call this every frame.</summary>
        /// <param name="tick">The current time in milliseconds, on the same clock as the inputs.</param>
        public SongSelectionCommand Process(StickInput? leftStick, StickInput? rightStick, double tick)
        {
            AddHit(leftStick);
            AddHit(rightStick);
            if (_hits.Count == 0)
            {
                return SongSelectionCommand.None;
            }

            _hits.Sort((a, b) => a.StartAt.CompareTo(b.StartAt));
            var first = _hits[0];
            if (_hits.Exists(hit => hit.Pane != first.Pane && IsAtOnce(hit, first)))
            {
                _hits.RemoveAll(hit => IsAtOnce(hit, first));
                return SongSelectionCommand.Confirm;
            }

            if (tick - first.StartAt <= BothPanesWindow)
            {
                return SongSelectionCommand.None; // The other pane may be hit soon
            }

            // Both sticks hitting the same pane at once are regarded as one hit
            _hits.RemoveAll(hit => IsAtOnce(hit, first));
            return first.Pane == PaneType.LeftPane ? SongSelectionCommand.Left : SongSelectionCommand.Right;
        }

        private void AddHit(StickInput? stick)
        {
            if (stick is { Type: StickInputType.KeyDown } hit)
            {
                _hits.Add(hit);
            }
        }

        private static bool IsAtOnce(StickInput a, StickInput b)
        {
            return Math.Abs(a.StartAt - b.StartAt) <= BothPanesWindow;
        }
    }
}
