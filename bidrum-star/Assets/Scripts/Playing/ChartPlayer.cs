using System;
using BidrumStar.Inputs;
using BidrumStar.Judgement;
using BidrumStar.Songs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BidrumStar.Playing
{
    /// <summary>
    /// Renders what <see cref="ChartPlayerController"/> gives.
    /// Only the input effect is handled here, by <see cref="SetStickInput"/>.
    /// </summary>
    public class ChartPlayer : MonoBehaviour
    {
        // Durations in seconds
        private const float BlinkInterval = 1f;
        private const float BlinkDuration = 0.3f;
        private const float JangguPulseDuration = 0.25f;

        [SerializeField] private ChartPlayerPane leftPane;
        [SerializeField] private ChartPlayerPane rightPane;
        [SerializeField] private ChartPlayerBackgroundVideo backgroundVideo;
        [Tooltip("Displayed if there's no background video")]
        [SerializeField] private ChartPlayerCoverImage coverImage;
        [Tooltip("Covers the background to darken it, if the player wants")]
        [SerializeField] private Image backgroundDim;
        [SerializeField] private HitSoundPlayer hitSound;

        [Header("Janggu")]
        [SerializeField] private RectTransform janggu;
        [SerializeField] private float jangguPulseScale = 1.125f;

        [Header("Accuracy (moves from start Y to end Y)")]
        [SerializeField] private Image accuracyImage;
        [SerializeField] private float accuracyStartY = 80;
        [SerializeField] private float accuracyEndY = 165;
        [SerializeField] private Sprite ppppPerfectSprite;
        [SerializeField] private Sprite perfectSprite;
        [SerializeField] private Sprite greatSprite;
        [SerializeField] private Sprite goodSprite;
        [SerializeField] private Sprite badSprite;
        [SerializeField] private Sprite missSprite;

        [Header("Combo (moves from start Y to end Y)")]
        [SerializeField] private TMP_Text comboText;
        [SerializeField] private float comboStartY = 80;
        [SerializeField] private float comboEndY = -170;

        [Header("Health")]
        [Tooltip("Its right anchor is moved by the health")]
        [SerializeField] private RectTransform healthFill;

        private PaneType? _leftStick;
        private PaneType? _rightStick;
        private float _lastHitTime = float.NegativeInfinity;
        private int? _renderedCombo;

        /// <summary>
        /// Whether the background video is ready to start, or there's none.
        /// Wait for it before starting the song, while the time of the presenter is negative.
        /// </summary>
        public bool IsVideoLoaded => ChartPlayerController.BackgroundVideo is not { } video ||
            backgroundVideo.IsLoaded(video);

        /// <summary>
        /// Updates the input effect and plays the hit sound. Call this once every frame.
        /// Pass null for a stick which touches nothing.
        /// </summary>
        public void SetStickInput(StickInput? leftStick, StickInput? rightStick)
        {
            if (leftStick?.Type == StickInputType.KeyDown || rightStick?.Type == StickInputType.KeyDown)
            {
                _lastHitTime = Time.time;
            }

            hitSound.Process(leftStick, rightStick);
            _leftStick = leftStick?.Pane;
            _rightStick = rightStick?.Pane;
        }

        private void OnEnable()
        {
            ChartPlayerController.Register(this);
        }

        private void OnDisable()
        {
            ChartPlayerController.Unregister(this);
        }

        private void LateUpdate()
        {
            RenderBackground();
            RenderInputEffect();
            RenderPane(leftPane);
            RenderPane(rightPane);
            RenderAccuracy(ChartPlayerController.Accuracy);
            RenderCombo(ChartPlayerController.Combo);
            RenderHealth();
        }

        private void RenderBackground()
        {
            var video = ChartPlayerController.BackgroundVideo;
            backgroundVideo.Render(video);

            var hasVideo = video.HasValue && !backgroundVideo.HasFailed;
            coverImage.Render(hasVideo ? null : ChartPlayerController.CoverImageUrl);
            backgroundDim.enabled = ChartPlayerController.IsBackgroundDark;
        }

        private void RenderInputEffect()
        {
            var blink = Easing.QuadOut(Mathf.Clamp01(1 - Time.time % BlinkInterval / BlinkDuration));
            leftPane.RenderFlash(IsPressed(PaneType.LeftPane), blink);
            rightPane.RenderFlash(IsPressed(PaneType.RightPane), blink);

            var pulseProgress = Mathf.Clamp01((Time.time - _lastHitTime) / JangguPulseDuration);
            janggu.localScale = Vector3.one * Mathf.Lerp(jangguPulseScale, 1, Easing.BounceInOut(pulseProgress));
        }

        private bool IsPressed(PaneType pane)
        {
            return _leftStick == pane || _rightStick == pane;
        }

        private static void RenderPane(ChartPlayerPane pane)
        {
            pane.RenderBeatBands(ChartPlayerController.BeatBands);
            pane.RenderBeatGuidelines(ChartPlayerController.BeatGuidelines);
            pane.RenderNotes(ChartPlayerController.Notes);
            pane.RenderHitNotes(ChartPlayerController.HitNotes);
        }

        private void RenderAccuracy(DisplayedAccuracy? accuracy)
        {
            accuracyImage.gameObject.SetActive(accuracy.HasValue);
            if (accuracy.HasValue)
            {
                accuracyImage.sprite = GetAccuracySprite(accuracy.Value.Accuracy);
                RenderPopup(accuracyImage, accuracyStartY, accuracyEndY, accuracy.Value.DisplayProgress);
            }
        }

        private void RenderCombo(DisplayedCombo? combo)
        {
            comboText.gameObject.SetActive(combo.HasValue);
            if (combo.HasValue)
            {
                if (_renderedCombo != combo.Value.Combo)
                {
                    _renderedCombo = combo.Value.Combo;
                    comboText.text = Texts.Get("player.combo", combo.Value.Combo);
                }

                RenderPopup(comboText, comboStartY, comboEndY, combo.Value.DisplayProgress);
            }
        }

        private void RenderHealth()
        {
            var maxHealth = ChartPlayerController.MaxHealth;
            var ratio = maxHealth > 0 ? Mathf.Clamp01((float)ChartPlayerController.Health / maxHealth) : 0;
            healthFill.anchorMax = new Vector2(ratio, healthFill.anchorMax.y);
        }

        private static void RenderPopup(Graphic graphic, float startY, float endY, float displayProgress)
        {
            var progress = Easing.ExpoOut(displayProgress);
            graphic.rectTransform.anchoredPosition = new Vector2(0, Mathf.Lerp(startY, endY, progress));
            graphic.canvasRenderer.SetAlpha(progress);
        }

        private Sprite GetAccuracySprite(HitAccuracy accuracy)
        {
            return accuracy switch
            {
                HitAccuracy.PPPPerfect => ppppPerfectSprite,
                HitAccuracy.Perfect => perfectSprite,
                HitAccuracy.Great => greatSprite,
                HitAccuracy.Good => goodSprite,
                HitAccuracy.Bad => badSprite,
                HitAccuracy.Miss => missSprite,
                _ => throw new ArgumentOutOfRangeException(nameof(accuracy), accuracy, null),
            };
        }
    }
}
