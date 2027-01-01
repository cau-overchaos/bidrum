using UnityEngine;
using UnityEngine.SceneManagement;

namespace BidrumStar.Screens
{
    /// <summary>Starts a new game when any key is pressed.</summary>
    public class TitleScreen : MonoBehaviour
    {
        [SerializeField] private HitDrumPrompt prompt;

        [Header("Logo animation")]
        [SerializeField] private RectTransform logo;
        [SerializeField] private float logoScale = 1.04f;
        [Tooltip("In seconds")]
        [SerializeField] private float logoInterval = 2.4f;

        private void Update()
        {
            var wave = (1 - Mathf.Cos(Time.unscaledTime / logoInterval * 2 * Mathf.PI)) / 2;
            logo.localScale = Vector3.one * Mathf.Lerp(1, logoScale, wave);

            if (prompt.IsPressed)
            {
                enabled = false; // The scene is changed in the next frame
                GameContext.Reset();
                SceneManager.LoadScene(SceneNames.SongSelection);
            }
        }
    }
}
