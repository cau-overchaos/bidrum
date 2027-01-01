using TMPro;
using UnityEngine;

namespace BidrumStar.Selection
{
    /// <summary>Counts down the time left to select, and displays it in seconds.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public class SelectionTimer : MonoBehaviour
    {
        /// <summary>A longer frame, e.g. loading the scene, doesn't use up more time than this, in seconds.</summary>
        private const float MaxDeltaTime = 0.1f;

        [Tooltip("In seconds")]
        [SerializeField] private float duration = 60;
        [Tooltip("The color is changed when this time is left, in seconds")]
        [SerializeField] private float warningTime = 10;
        [SerializeField] private Color color = Color.white;
        [SerializeField] private Color warningColor = Color.red;

        private TMP_Text _text;
        private float _timeLeft;
        private bool _isRunning;

        public bool IsFinished => _timeLeft <= 0;

        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
            _timeLeft = duration;
            Render();
        }

        private void Update()
        {
            if (_isRunning)
            {
                _timeLeft = Mathf.Max(_timeLeft - Mathf.Min(Time.unscaledDeltaTime, MaxDeltaTime), 0);
                Render();
            }
        }

        /// <summary>Starts from the full time.</summary>
        public void Restart()
        {
            _timeLeft = duration;
            _isRunning = true;
        }

        /// <summary>Stops the time, which is still displayed.</summary>
        public void Stop()
        {
            _isRunning = false;
        }

        private void Render()
        {
            _text.text = Mathf.CeilToInt(_timeLeft).ToString();
            _text.color = _timeLeft <= warningTime ? warningColor : color;
        }
    }
}
