using BidrumStar.Playing;
using BidrumStar.Songs;
using UnityEngine;

namespace BidrumStar.Tutorial
{
    /// <summary>
    /// Shows which stick should hit which side of the janggu, in time with the notes.
    /// The pivot of a stick should be its tip.
    /// </summary>
    public class TutorialStickGuide : MonoBehaviour
    {
        [SerializeField] private RectTransform leftStick;
        [SerializeField] private RectTransform rightStick;

        [Header("Tip position (distance from the center of the janggu)")]
        [SerializeField] private float idleDistance = 170;
        [SerializeField] private float hitDistance = 92;

        [Header("Angle (in degrees)")]
        [SerializeField] private float idleAngle = 28;
        [SerializeField] private float hitAngle = 14;

        [Header("Durations in seconds")]
        [SerializeField] private float approachDuration = 0.25f;
        [SerializeField] private float recoilDuration = 0.4f;

        /// <param name="step">The current step.</param>
        /// <param name="tick">The position in the step, in milliseconds.</param>
        public void Render(TutorialStep step, double tick)
        {
            RenderStick(leftStick, StickType.LeftStick, PaneType.LeftPane, step, tick);
            RenderStick(rightStick, StickType.RightStick, PaneType.RightPane, step, tick);
        }

        private void RenderStick(RectTransform stickImage, StickType stick, PaneType pane, TutorialStep step,
            double tick)
        {
            stickImage.gameObject.SetActive(step.Stick == null || step.Stick == stick);

            // 1 when the stick touches the janggu, 0 when it's at rest
            var closeness = 0f;
            foreach (var chunk in step.Chart.Chunks)
            {
                if (chunk.Note == null || chunk.Note.StickType != stick || chunk.Timing is not { } timing)
                {
                    continue;
                }

                pane = chunk.Note.PaneType;
                var approach = Mathf.Clamp01(1 + (float)(tick - timing) / 1000 / approachDuration);
                var sinceEnd = (float)(tick - timing - (chunk.Note.Duration ?? 0)) / 1000;
                var recoil = Easing.QuadOut(Mathf.Clamp01(sinceEnd / recoilDuration));
                closeness = Mathf.Max(closeness, approach * approach * (1 - recoil));
            }

            var side = pane == PaneType.LeftPane ? -1 : 1;
            stickImage.anchoredPosition = new Vector2(
                side * Mathf.Lerp(idleDistance, hitDistance, closeness),
                stickImage.anchoredPosition.y);
            stickImage.localEulerAngles = new Vector3(0, 0, -side * Mathf.Lerp(idleAngle, hitAngle, closeness));
        }
    }
}
