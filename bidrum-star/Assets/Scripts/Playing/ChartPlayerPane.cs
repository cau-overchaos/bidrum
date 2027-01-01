using System.Collections.Generic;
using BidrumStar.Songs;
using UnityEngine;
using UnityEngine.UI;

namespace BidrumStar.Playing
{
    /// <summary>Renders one side of the chart player.</summary>
    public class ChartPlayerPane : MonoBehaviour
    {
        [SerializeField] private PaneType paneType;

        [Header("Flash (covers the background)")]
        [SerializeField] private Image flash;
        [SerializeField, Range(0, 1)] private float pressedAlpha = 0.2f;
        [SerializeField, Range(0, 1)] private float blinkAlpha = 0.03f;
        [Tooltip("Time to fade out after the pane is released, in seconds")]
        [SerializeField] private float fadeOutDuration = 0.3f;

        [Header("Lines")]
        [Tooltip("The narrow line, for the stick of the other side")]
        [SerializeField] private ChartPlayerLine topLine;
        [Tooltip("The wide line, for the stick of this side")]
        [SerializeField] private ChartPlayerLine bottomLine;
        [Tooltip("The distance of position 1.0")]
        [SerializeField] private float noteWidth = 40;
        [Tooltip("How far a note flies up when it's hit")]
        [SerializeField] private float hitNoteRise = 100;

        [Header("Hold notes")]
        [SerializeField] private Color idleHoldColor = new(0.75f, 0.75f, 0.75f, 0.8f);
        [SerializeField] private Color activeHoldColor = Color.white;
        [SerializeField] private Color missedHoldColor = new(0.6f, 0.6f, 0.6f, 0.35f);

        [Header("Beat guidelines")]
        [SerializeField] private Image beatGuidelinePrefab;
        [SerializeField] private RectTransform beatGuidelines;
        [SerializeField] private Color evenBeatColor = new(1, 1, 1, 0.24f);
        [SerializeField] private Color oddBeatColor = new(1, 1, 1, 0.12f);

        [Header("Beat bands (the lighter background of every other beat)")]
        [SerializeField] private Image beatBandPrefab;
        [SerializeField] private RectTransform beatBands;

        private ViewPool<Image> _beatGuidelinePool;
        private ViewPool<Image> _beatBandPool;
        private float _lastPressedTime = float.NegativeInfinity;

        // Notes come from the outside of the screen toward the center
        private float Direction => paneType == PaneType.LeftPane ? -1 : 1;

        private void Awake()
        {
            topLine.Initialize();
            bottomLine.Initialize();
            _beatGuidelinePool = new ViewPool<Image>(beatGuidelinePrefab, beatGuidelines);
            _beatBandPool = new ViewPool<Image>(beatBandPrefab, beatBands);
        }

        /// <param name="isPressed">Whether any stick is touching this pane.</param>
        /// <param name="blink">The strength of the blinking, from 0 to 1.</param>
        public void RenderFlash(bool isPressed, float blink)
        {
            if (isPressed)
            {
                _lastPressedTime = Time.time;
            }

            var fadeOut = Easing.QuadOut(Mathf.Clamp01((Time.time - _lastPressedTime) / fadeOutDuration));
            var color = flash.color;
            color.a = pressedAlpha * (1 - fadeOut) + blinkAlpha * blink;
            flash.color = color;
        }

        public void RenderNotes(IReadOnlyList<DisplayedNote> notes)
        {
            topLine.Notes.Begin();
            topLine.Holds.Begin();
            bottomLine.Notes.Begin();
            bottomLine.Holds.Begin();
            for (var i = 0; i < notes.Count; i++)
            {
                var note = notes[i];
                if (note.PaneType == paneType)
                {
                    var line = GetLine(note.StickType);
                    var view = line.Notes.Next();
                    view.sprite = line.GetNoteSprite(note);
                    view.rectTransform.anchoredPosition = new Vector2(GetX(note.StartPosition), 0);
                    view.color = note.IsMissed ? missedHoldColor : Color.white;

                    if (note.EndPosition.HasValue)
                    {
                        RenderHold(line, note, note.EndPosition.Value - note.StartPosition);
                    }
                }
            }

            topLine.Notes.End();
            topLine.Holds.End();
            bottomLine.Notes.End();
            bottomLine.Holds.End();
        }

        private void RenderHold(ChartPlayerLine line, DisplayedNote note, float length)
        {
            var view = line.Holds.Next();
            view.sprite = line.GetHoldSprite(note);
            var rect = view.rectTransform;
            rect.anchoredPosition = new Vector2(GetX(note.StartPosition), 0);
            rect.sizeDelta = new Vector2(length * noteWidth, rect.sizeDelta.y);
            rect.localScale = new Vector3(Direction, 1, 1);
            view.color = note.IsMissed ? missedHoldColor
                : note.Holding == true ? activeHoldColor
                : idleHoldColor;
        }

        public void RenderHitNotes(IReadOnlyList<DisplayedHitNote> hitNotes)
        {
            topLine.HitNotes.Begin();
            bottomLine.HitNotes.Begin();
            for (var i = 0; i < hitNotes.Count; i++)
            {
                var note = hitNotes[i].Note;
                if (note.PaneType == paneType)
                {
                    var progress = Easing.CircOut(hitNotes[i].DisplayProgress);
                    var line = GetLine(note.StickType);
                    var view = line.HitNotes.Next();
                    view.sprite = line.GetNoteSprite(note);
                    view.rectTransform.anchoredPosition =
                        new Vector2(GetX(note.StartPosition), hitNoteRise * progress);
                    view.canvasRenderer.SetAlpha(1 - progress);
                }
            }

            topLine.HitNotes.End();
            bottomLine.HitNotes.End();
        }

        public void RenderBeatGuidelines(IReadOnlyList<DisplayedBeatGuideline> guidelines)
        {
            _beatGuidelinePool.Begin();
            for (var i = 0; i < guidelines.Count; i++)
            {
                var view = _beatGuidelinePool.Next();
                view.rectTransform.anchoredPosition = new Vector2(GetX(guidelines[i].Position), 0);
                view.color = guidelines[i].IsEvenBeat ? evenBeatColor : oddBeatColor;
            }

            _beatGuidelinePool.End();
        }

        public void RenderBeatBands(IReadOnlyList<DisplayedBeatBand> bands)
        {
            _beatBandPool.Begin();
            for (var i = 0; i < bands.Count; i++)
            {
                var band = bands[i];
                var rect = _beatBandPool.Next().rectTransform;
                rect.anchoredPosition = new Vector2(GetX((band.StartPosition + band.EndPosition) / 2), 0);
                rect.sizeDelta = new Vector2((band.EndPosition - band.StartPosition) * noteWidth, 0);
            }

            _beatBandPool.End();
        }

        private ChartPlayerLine GetLine(StickType stick)
        {
            var isSameSide = (stick == StickType.LeftStick) == (paneType == PaneType.LeftPane);
            return isSameSide ? bottomLine : topLine;
        }

        private float GetX(float position)
        {
            return position * noteWidth * Direction;
        }
    }
}
