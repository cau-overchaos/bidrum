using System.Collections.Generic;
using BidrumStar.Inputs;
using BidrumStar.Playing;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BidrumStar.Tutorial
{
    /// <summary>
    /// Plays the steps of the tutorial with the chart player in the scene. It goes to the song selection after the last
    /// step, or when the player exits by <see cref="TutorialExitGauge"/>.
    /// </summary>
    public class TutorialScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text message;
        [SerializeField] private TutorialCharacter character;
        [SerializeField] private TutorialStickGuide stickGuide;
        [SerializeField] private TutorialExitGauge exitGauge;

        private KeyboardStickReader _stickReader;
        private List<TutorialStep> _steps;
        private int _stepIndex;
        private double _stepStartTime;
        private SongPlayerDataPresenter _presenter;
        private DemoStickReader _demoStickReader; // Null if the player should hit the notes

        private TutorialStep Step => _steps[_stepIndex];

        // The same clock as the key presses, so that they're judged accurately
        private double Tick => (Time.realtimeSinceStartupAsDouble - _stepStartTime) * 1000;

        private void Start()
        {
            _stickReader = new KeyboardStickReader();
            _steps = TutorialStep.CreateAll();
            StartStep(0);
        }

        private void Update()
        {
            if (Tick >= Step.Duration)
            {
                if (_stepIndex == _steps.Count - 1)
                {
                    Finish();
                    return;
                }

                StartStep(_stepIndex + 1);
            }

            var tick = Tick;
            var (leftStick, rightStick) = _stickReader.Read(tick);
            exitGauge.Process(leftStick, rightStick);
            if (exitGauge.IsCompleted)
            {
                Finish();
                return;
            }

            if (_demoStickReader != null)
            {
                (leftStick, rightStick) = _demoStickReader.Read(tick);
            }

            ChartPlayerController.SetStickInput(leftStick, rightStick);
            _presenter.Process(leftStick, rightStick, tick);
            stickGuide.Render(Step, tick);
        }

        private void OnDestroy()
        {
            _stickReader?.Dispose();
            ChartPlayerController.SetDataPresenter(null);
        }

        private void StartStep(int index)
        {
            _stepIndex = index;
            _stepStartTime = Time.realtimeSinceStartupAsDouble;
            message.text = Texts.Get(Step.MessageKey);
            character.MakeRoom(Step);

            // A presenter plays its chart only once
            _presenter = new SongPlayerDataPresenter(Step.Chart);
            _demoStickReader = Step.IsDemo ? new DemoStickReader(Step.Chart) : null;
            ChartPlayerController.SetDataPresenter(_presenter);
        }

        private void Finish()
        {
            enabled = false; // The scene is changed in the next frame
            SceneManager.LoadScene(SceneNames.SongSelection);
        }
    }
}
