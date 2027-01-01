using BidrumStar.Playing;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BidrumStar.Screens
{
    /// <summary>Ends the game, and goes to the title after a while.</summary>
    public class GameOverScreen : MonoBehaviour
    {
        [SerializeField] private CanvasGroup content;

        [Header("Durations in seconds")]
        [SerializeField] private float fadeInDuration = 0.8f;
        [Tooltip("Time until the title is displayed")]
        [SerializeField] private float displayDuration = 4;

        private float _startTime;

        private void Start()
        {
            GameContext.Reset();
            _startTime = Time.unscaledTime;
            content.alpha = 0;
        }

        private void Update()
        {
            var elapsed = Time.unscaledTime - _startTime;
            content.alpha = Easing.QuadOut(Mathf.Clamp01(elapsed / fadeInDuration));
            if (elapsed >= displayDuration)
            {
                enabled = false; // The scene is changed in the next frame
                SceneManager.LoadScene(SceneNames.Title);
            }
        }
    }
}
