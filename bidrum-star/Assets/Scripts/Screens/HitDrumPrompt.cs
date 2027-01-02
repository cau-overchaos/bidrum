using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BidrumStar.Screens
{
    /// <summary>A blinking text which tells to hit the drum, and detects any key press.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public class HitDrumPrompt : MonoBehaviour
    {
        [Tooltip("Keys are ignored and the text is hidden until this time passes, in seconds")]
        [SerializeField] private float delay;
        [Tooltip("In seconds")]
        [SerializeField] private float blinkInterval = 1.6f;
        [SerializeField, Range(0, 1)] private float minAlpha = 0.25f;

        private TMP_Text _text;
        private float _startTime;

        private float Elapsed => Time.unscaledTime - _startTime - delay;

        /// <summary>Whether a key is pressed in this frame.</summary>
        public bool IsPressed => Elapsed >= 0 && IsAnyKeyPressed();

        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
        }

        private void OnEnable()
        {
            _startTime = Time.unscaledTime;
            _text.alpha = 0;
        }

        private void Update()
        {
            var wave = (1 - Mathf.Cos(Elapsed / blinkInterval * 2 * Mathf.PI)) / 2;
            _text.alpha = Elapsed < 0 ? 0 : Mathf.Lerp(minAlpha, 1, wave);
        }

        private static bool IsAnyKeyPressed()
        {
            if (Keyboard.current == null)
            {
                return false;
            }

            // Keyboard.anyKey isn't used, because it doesn't detect a new key while another key is held
            foreach (var key in Keyboard.current.allKeys)
            {
                if (key is { wasPressedThisFrame: true })
                {
                    return true;
                }
            }

            return false;
        }
    }
}
