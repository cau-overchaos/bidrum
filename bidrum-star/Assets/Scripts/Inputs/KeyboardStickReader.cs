using System;
using BidrumStar.Songs;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BidrumStar.Inputs
{
    /// <summary>
    /// Reads the sticks from the keyboard. Dispose it when it's not used anymore.
    /// <list type="bullet">
    /// <item>Left stick: D (left pane), I (right pane)</item>
    /// <item>Right stick: E (left pane), J (right pane)</item>
    /// </list>
    /// </summary>
    public sealed class KeyboardStickReader : IDisposable
    {
        private readonly PaneKey[] _leftStickKeys =
        {
            new("<Keyboard>/d", PaneType.LeftPane),
            new("<Keyboard>/i", PaneType.RightPane),
        };

        private readonly PaneKey[] _rightStickKeys =
        {
            new("<Keyboard>/e", PaneType.LeftPane),
            new("<Keyboard>/j", PaneType.RightPane),
        };

        /// <summary>Reads the current input. Call this once every tick, because a keydown is given only once.</summary>
        /// <param name="tick">The current position of the song in milliseconds.</param>
        public (StickInput? LeftStick, StickInput? RightStick) Read(double tick)
        {
            var now = Time.realtimeSinceStartupAsDouble;
            return (ReadStick(_leftStickKeys, tick, now), ReadStick(_rightStickKeys, tick, now));
        }

        public void Dispose()
        {
            foreach (var key in _leftStickKeys)
            {
                key.Dispose();
            }

            foreach (var key in _rightStickKeys)
            {
                key.Dispose();
            }
        }

        private static StickInput? ReadStick(PaneKey[] keys, double tick, double now)
        {
            // A stick can touch only one pane at once, so the key pressed last is used
            PaneKey latest = null;
            foreach (var key in keys)
            {
                if (key.IsNew)
                {
                    key.StartAt = tick - (now - key.PressedTime) * 1000;
                }

                if ((key.IsNew || key.IsPressed) && (latest == null || key.PressedTime > latest.PressedTime))
                {
                    latest = key;
                }
            }

            StickInput? input = null;
            if (latest != null)
            {
                var type = latest.IsNew ? StickInputType.KeyDown : StickInputType.KeyPress;
                input = new StickInput(type, latest.Pane, latest.StartAt);
            }

            foreach (var key in keys)
            {
                key.IsNew = false;
            }

            return input;
        }

        private sealed class PaneKey : IDisposable
        {
            private readonly InputAction _action;

            public PaneType Pane { get; }

            /// <summary>Whether it's pressed after the last read, even if it's already released.</summary>
            public bool IsNew { get; set; }

            /// <summary>The time of the last press, in seconds since the game started.</summary>
            public double PressedTime { get; private set; }

            /// <summary>The time of the last press, as a position of the song in milliseconds.</summary>
            public double StartAt { get; set; }

            public bool IsPressed => _action.IsPressed();

            public PaneKey(string binding, PaneType pane)
            {
                Pane = pane;
                _action = new InputAction(type: InputActionType.Button, binding: binding);
                _action.performed += context =>
                {
                    IsNew = true;
                    PressedTime = context.time;
                };
                _action.Enable();
            }

            public void Dispose()
            {
                _action.Dispose();
            }
        }
    }
}
