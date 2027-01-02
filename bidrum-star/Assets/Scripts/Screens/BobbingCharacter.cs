using UnityEngine;

namespace BidrumStar.Screens
{
    /// <summary>
    /// Moves a character down and up by turns. It never goes above where it's placed, because the bottom of the picture
    /// would be seen.
    /// </summary>
    public class BobbingCharacter : MonoBehaviour
    {
        [SerializeField] private float distance = 16;
        [Tooltip("Time between the starts of two moves, in seconds")]
        [SerializeField] private float interval = 1;
        [Tooltip("How long a move takes, in seconds")]
        [SerializeField] private float moveDuration = 0.5f;

        private RectTransform _transform;
        private Vector2 _position;

        private void Awake()
        {
            _transform = (RectTransform)transform;
            _position = _transform.anchoredPosition;
        }

        private void Update()
        {
            var time = Mathf.Repeat(Time.unscaledTime, interval * 2);
            var isMovingDown = time < interval;
            var progress = Mathf.SmoothStep(0, 1, Mathf.Repeat(time, interval) / moveDuration);
            var offset = distance * (isMovingDown ? progress : 1 - progress);
            _transform.anchoredPosition = _position + Vector2.down * offset;
        }
    }
}
