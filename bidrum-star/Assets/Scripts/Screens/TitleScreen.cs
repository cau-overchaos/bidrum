using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BidrumStar.Screens
{
    /// <summary>
    /// Makes the game fullscreen, repeats the copyright notices, the demo and the title, and starts a new game when
    /// any key is pressed.
    /// </summary>
    public class TitleScreen : MonoBehaviour
    {
        /// <summary>
        /// A screen in the loop, such as a copyright notice. It can also end early by deactivating itself.
        /// </summary>
        [Serializable]
        private struct LoopScreen
        {
            public GameObject screen;
            [Tooltip("In seconds")]
            public float duration;
        }

        // A long frame (e.g. while loading or becoming fullscreen) shouldn't skip a screen
        private const float MaxDeltaTime = 0.1f;

        [SerializeField] private HitDrumPrompt prompt;
        [Tooltip("Displayed one by one in this order, again and again")]
        [SerializeField] private LoopScreen[] screens;

        [Header("Logo animation")]
        [SerializeField] private RectTransform logo;
        [SerializeField] private float logoScale = 1.04f;
        [Tooltip("In seconds")]
        [SerializeField] private float logoInterval = 2.4f;

        private int _screenIndex;
        private float _remainingTime;

        private void Awake()
        {
            ShowScreen(0);
        }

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
                return;
            }

            _remainingTime -= Mathf.Min(Time.unscaledDeltaTime, MaxDeltaTime);
            if (_remainingTime <= 0 || !screens[_screenIndex].screen.activeSelf)
            {
                ShowScreen((_screenIndex + 1) % screens.Length);
            }
        }

        private void ShowScreen(int index)
        {
            _screenIndex = index;
            _remainingTime = screens[index].duration;
            for (var i = 0; i < screens.Length; i++)
            {
                screens[i].screen.SetActive(i == index);
            }
        }
    }
}
