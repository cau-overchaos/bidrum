using BidrumStar.Playing;
using UnityEngine;
using UnityEngine.UI;

namespace BidrumStar.Selection
{
    /// <summary>
    /// Shows which pane of the janggu should be hit, by arrows repeatedly hitting it.
    /// Deactivate the slot of an arrow if its pane shouldn't be hit.
    /// </summary>
    public class JangguHint : MonoBehaviour
    {
        [SerializeField] private RectTransform janggu;
        [SerializeField] private Image leftArrow;
        [SerializeField] private Image rightArrow;

        [Header("Animation (durations in seconds)")]
        [SerializeField] private float interval = 1.2f;
        [SerializeField] private float approachDuration = 0.25f;
        [SerializeField] private float recoilDuration = 0.4f;
        [Tooltip("How far the arrows are from the janggu before hitting it")]
        [SerializeField] private float arrowDistance = 14;
        [SerializeField, Range(0, 1)] private float idleArrowAlpha = 0.5f;
        [SerializeField] private float hitScale = 1.18f;

        private void Update()
        {
            // All hints use the same clock, so they move together
            var time = Mathf.Repeat(Time.unscaledTime, interval);
            var approach = Mathf.Clamp01(time / approachDuration);
            var recoil = Easing.QuadOut(Mathf.Clamp01((time - approachDuration) / recoilDuration));

            // 1 when the arrows touch the janggu, 0 when they're at rest
            var closeness = approach < 1 ? approach * approach : 1 - recoil;
            RenderArrow(leftArrow, -1, closeness);
            RenderArrow(rightArrow, 1, closeness);
            janggu.localScale = Vector3.one * (approach < 1 ? 1 : Mathf.Lerp(hitScale, 1, recoil));
        }

        private void RenderArrow(Image arrow, float side, float closeness)
        {
            arrow.rectTransform.anchoredPosition = new Vector2(side * arrowDistance * (1 - closeness), 0);
            arrow.canvasRenderer.SetAlpha(Mathf.Lerp(idleArrowAlpha, 1, closeness));
        }
    }
}
