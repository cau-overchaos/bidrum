using System;
using BidrumStar.Inputs;
using BidrumStar.Songs;

namespace BidrumStar.Selection
{
    public enum SongSelectionCommand
    {
        None,
        PreviousSong,
        NextSong,
        LowerLevel,
        HigherLevel,
        Confirm,
    }

    /// <summary>
    /// Converts stick hits into commands.
    /// <list type="bullet">
    /// <item>Left stick on the left pane: previous song</item>
    /// <item>Right stick on the right pane: next song</item>
    /// <item>Both of them at once: confirm</item>
    /// <item>Right stick on the left pane: lower level</item>
    /// <item>Left stick on the right pane: higher level</item>
    /// </list>
    /// </summary>
    public sealed class SongSelectionInput
    {
        /// <summary>Two hits within this time are regarded as hitting both panes at once, in milliseconds.</summary>
        private const double BothPanesWindow = 100;

        // The hits waiting for the other stick, in milliseconds
        private double? _leftHit;
        private double? _rightHit;

        /// <summary>Call this every frame.</summary>
        /// <param name="tick">The current time in milliseconds, on the same clock as the inputs.</param>
        public SongSelectionCommand Process(StickInput? leftStick, StickInput? rightStick, double tick)
        {
            if (IsHit(leftStick, PaneType.LeftPane))
            {
                _leftHit = leftStick.Value.StartAt;
            }

            if (IsHit(rightStick, PaneType.RightPane))
            {
                _rightHit = rightStick.Value.StartAt;
            }

            var isLower = IsHit(rightStick, PaneType.LeftPane);
            var isHigher = IsHit(leftStick, PaneType.RightPane);
            if (isLower != isHigher)
            {
                return isLower ? SongSelectionCommand.LowerLevel : SongSelectionCommand.HigherLevel;
            }

            if (_leftHit.HasValue && _rightHit.HasValue &&
                Math.Abs(_leftHit.Value - _rightHit.Value) <= BothPanesWindow)
            {
                _leftHit = null;
                _rightHit = null;
                return SongSelectionCommand.Confirm;
            }

            // The earlier hit goes first
            var isLeftFirst = _leftHit.HasValue && !(_rightHit < _leftHit);
            if (isLeftFirst && tick - _leftHit > BothPanesWindow)
            {
                _leftHit = null;
                return SongSelectionCommand.PreviousSong;
            }

            if (!isLeftFirst && tick - _rightHit > BothPanesWindow)
            {
                _rightHit = null;
                return SongSelectionCommand.NextSong;
            }

            return SongSelectionCommand.None;
        }

        private static bool IsHit(StickInput? stick, PaneType pane)
        {
            return stick is { Type: StickInputType.KeyDown } input && input.Pane == pane;
        }
    }
}
