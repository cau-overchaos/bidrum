using UnityEngine;
using UnityEngine.SceneManagement;

namespace BidrumStar.Screens
{
    /// <summary>Makes the game fullscreen, and starts a new game when any key is pressed.</summary>
    public class TitleScreen : MonoBehaviour
    {
        [SerializeField] private HitDrumPrompt prompt;

        [Header("Logo animation")]
        [SerializeField] private RectTransform logo;
        [SerializeField] private float logoScale = 1.04f;
        [Tooltip("In seconds")]
        [SerializeField] private float logoInterval = 2.4f;

        private void Start()
        {
            // The player remembers the last window mode, so the default of the project isn't enough
            if (Screen.fullScreenMode != FullScreenMode.FullScreenWindow)
            {
                var desktop = Screen.currentResolution;
                Screen.SetResolution(desktop.width, desktop.height, FullScreenMode.FullScreenWindow);
            }
        }

        private void Update()
        {
            var wave = (1 - Mathf.Cos(Time.unscaledTime / logoInterval * 2 * Mathf.PI)) / 2;
            logo.localScale = Vector3.one * Mathf.Lerp(1, logoScale, wave);

            if (prompt.IsPressed)
            {
                enabled = false; // The scene is changed in the next frame
                GameContext.Reset();
                SceneManager.LoadScene(SceneNames.Tutorial);
            }
        }
    }
}
