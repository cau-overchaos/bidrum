using UnityEngine;
using UnityEngine.UI;

namespace BidrumStar.Screens
{
    /// <summary>
    /// Rings spreading like ripples of a drum hit, and bubbles slowly rising from where they're placed.
    /// </summary>
    public class AnimatedBackground : MonoBehaviour
    {
        [Header("Rings")]
        [SerializeField] private Graphic[] rings;
        [Tooltip("How long a ring spreads, in seconds")]
        [SerializeField] private float ringDuration = 12;
        [SerializeField] private float minRingScale = 0.1f;
        [SerializeField] private float maxRingScale = 2.4f;

        [Header("Bubbles")]
        [SerializeField] private RectTransform[] bubbles;
        [Tooltip("How many times of its own size a bubble rises per second")]
        [SerializeField] private float riseSpeed = 0.15f;
        [Tooltip("How far bubbles sway sideways")]
        [SerializeField] private float swayDistance = 20;
        [Tooltip("In seconds")]
        [SerializeField] private float swayInterval = 8;

        private RectTransform _transform;
        private Vector2[] _bubblePositions;

        private void Awake()
        {
            _transform = (RectTransform)transform;
            _bubblePositions = System.Array.ConvertAll(bubbles, bubble => bubble.anchoredPosition);
        }

        private void Update()
        {
            // All backgrounds use the same clock, so the animation continues when the screen is changed
            var time = Time.unscaledTime;
            for (var i = 0; i < rings.Length; i++)
            {
                RenderRing(rings[i], Mathf.Repeat(time / ringDuration + (float)i / rings.Length, 1));
            }

            for (var i = 0; i < bubbles.Length; i++)
            {
                RenderBubble(bubbles[i], _bubblePositions[i], time, i);
            }
        }

        private void RenderRing(Graphic ring, float progress)
        {
            ring.rectTransform.localScale = Vector3.one * Mathf.Lerp(minRingScale, maxRingScale, progress);
            ring.canvasRenderer.SetAlpha(Mathf.Sin(progress * Mathf.PI));
        }

        private void RenderBubble(RectTransform bubble, Vector2 start, float time, int index)
        {
            // Goes back to the bottom after it's completely out of the top. Positions are from the center.
            var size = bubble.rect.height;
            var distance = _transform.rect.height + size;
            var y = Mathf.Repeat(start.y + distance / 2 + time * riseSpeed * size, distance) - distance / 2;
            var sway = Mathf.Sin((time / swayInterval + index * 0.37f) * 2 * Mathf.PI) * swayDistance;
            bubble.anchoredPosition = new Vector2(start.x + sway, y);
        }
    }
}
