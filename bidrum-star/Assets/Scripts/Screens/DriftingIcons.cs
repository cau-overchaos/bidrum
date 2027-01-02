using UnityEngine;

namespace BidrumStar.Screens
{
    /// <summary>
    /// Moves all children slowly from left to right, again and again. To add, remove or replace an icon, just edit the
    /// children. They start from where they're placed, and should be anchored to the center.
    /// </summary>
    public class DriftingIcons : MonoBehaviour
    {
        [Tooltip("In pixels per second")]
        [SerializeField] private float speed = 30;
        [Tooltip("The free space out of the screen. It should be wider than the widest icon.")]
        [SerializeField] private float margin = 320;

        [Header("Sway")]
        [Tooltip("How far the icons move up and down")]
        [SerializeField] private float swayDistance = 10;
        [Tooltip("In seconds")]
        [SerializeField] private float swayInterval = 7;

        private RectTransform _transform;
        private RectTransform[] _icons;
        private Vector2[] _positions;

        private void Awake()
        {
            _transform = (RectTransform)transform;
            _icons = new RectTransform[_transform.childCount];
            for (var i = 0; i < _icons.Length; i++)
            {
                _icons[i] = (RectTransform)_transform.GetChild(i);
            }

            _positions = System.Array.ConvertAll(_icons, icon => icon.anchoredPosition);
        }

        private void Update()
        {
            // All icons have the same speed, so they keep their arrangement
            var time = Time.unscaledTime;
            var distance = _transform.rect.width + margin;
            for (var i = 0; i < _icons.Length; i++)
            {
                var x = Mathf.Repeat(_positions[i].x + time * speed + distance / 2, distance) - distance / 2;
                var sway = Mathf.Sin((time / swayInterval + i * 0.37f) * 2 * Mathf.PI) * swayDistance;
                _icons[i].anchoredPosition = new Vector2(x, _positions[i].y + sway);
            }
        }
    }
}
