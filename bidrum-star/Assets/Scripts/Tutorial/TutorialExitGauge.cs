using BidrumStar.Inputs;
using UnityEngine;

namespace BidrumStar.Tutorial
{
    /// <summary>Detects that both panes are held long enough to exit the tutorial, and shows the progress.</summary>
    public class TutorialExitGauge : MonoBehaviour
    {
        [Tooltip("How long both panes should be held, in seconds")]
        [SerializeField] private float holdDuration = 3;
        [Tooltip("Its right anchor is moved by the progress")]
        [SerializeField] private RectTransform fill;

        private float? _startTime; // Null if both panes aren't held now

        /// <summary>Whether both panes were held long enough.</summary>
        public bool IsCompleted { get; private set; }

        /// <summary>Call this every frame with the input of the player.</summary>
        public void Process(StickInput? leftStick, StickInput? rightStick)
        {
            // A stick can touch only one pane, so both sticks are needed
            var isHolding = leftStick.HasValue && rightStick.HasValue && leftStick.Value.Pane != rightStick.Value.Pane;
            _startTime = isHolding ? _startTime ?? Time.unscaledTime : null;

            var progress = _startTime.HasValue
                ? Mathf.Clamp01((Time.unscaledTime - _startTime.Value) / holdDuration)
                : 0;
            fill.anchorMax = new Vector2(progress, fill.anchorMax.y);
            IsCompleted |= progress >= 1;
        }
    }
}
