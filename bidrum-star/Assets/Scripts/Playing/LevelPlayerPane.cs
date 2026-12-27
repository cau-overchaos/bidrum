using System.Collections.Generic;
using BidrumStar.Songs;
using UnityEngine;
using UnityEngine.UI;

namespace BidrumStar.Playing
{
    /// <summary>Renders one side of the level player.</summary>
    public class LevelPlayerPane : MonoBehaviour
    {
        [SerializeField] private PaneType paneType;

        [Header("Background")]
        [SerializeField] private CanvasGroup background;
        [SerializeField, Range(0, 1)] private float idleAlpha = 0.4f;
        [SerializeField, Range(0, 1)] private float pressedAlpha = 0.8f;
        [SerializeField, Range(0, 1)] private float blinkAlpha = 0.2f;

        [Header("Notes (placed relative to the center of the judgement line)")]
        [SerializeField] private Image leftStickNotePrefab;
        [SerializeField] private Image rightStickNotePrefab;
        [SerializeField] private RectTransform leftStickNotes;
        [SerializeField] private RectTransform rightStickNotes;
        [SerializeField] private RectTransform leftStickHitNotes;
        [SerializeField] private RectTransform rightStickHitNotes;
        [Tooltip("The distance of position 1.0")]
        [SerializeField] private float noteWidth = 40;
        [Tooltip("How far a note flies up when it's hit")]
        [SerializeField] private float hitNoteRise = 100;

        [Header("Hold notes (the art starts at its left edge and is mirrored on the left pane)")]
        [SerializeField] private Image leftStickHoldPrefab;
        [SerializeField] private Image rightStickHoldPrefab;
        [SerializeField] private RectTransform leftStickHolds;
        [SerializeField] private RectTransform rightStickHolds;
        [SerializeField] private Color idleHoldColor = new(0.75f, 0.75f, 0.75f, 0.8f);
        [SerializeField] private Color activeHoldColor = Color.white;
        [SerializeField] private Color missedHoldColor = new(0.35f, 0.35f, 0.35f, 0.7f);

        [Header("Beat guidelines")]
        [SerializeField] private Image beatGuidelinePrefab;
        [SerializeField] private RectTransform beatGuidelines;
        [SerializeField] private Color evenBeatColor = new(1, 1, 1, 0.24f);
        [SerializeField] private Color oddBeatColor = new(1, 1, 1, 0.12f);

        private ViewPool<Image> _leftStickNotePool;
        private ViewPool<Image> _rightStickNotePool;
        private ViewPool<Image> _leftStickHitNotePool;
        private ViewPool<Image> _rightStickHitNotePool;
        private ViewPool<Image> _leftStickHoldPool;
        private ViewPool<Image> _rightStickHoldPool;
        private ViewPool<Image> _beatGuidelinePool;

        private void Awake()
        {
            _leftStickNotePool = new ViewPool<Image>(leftStickNotePrefab, leftStickNotes);
            _rightStickNotePool = new ViewPool<Image>(rightStickNotePrefab, rightStickNotes);
            _leftStickHitNotePool = new ViewPool<Image>(leftStickNotePrefab, leftStickHitNotes);
            _rightStickHitNotePool = new ViewPool<Image>(rightStickNotePrefab, rightStickHitNotes);
            _leftStickHoldPool = new ViewPool<Image>(leftStickHoldPrefab, leftStickHolds);
            _rightStickHoldPool = new ViewPool<Image>(rightStickHoldPrefab, rightStickHolds);
            _beatGuidelinePool = new ViewPool<Image>(beatGuidelinePrefab, beatGuidelines);
        }

        /// <param name="isPressed">Whether any stick is touching this pane.</param>
        /// <param name="blink">The strength of the background blinking, from 0 to 1.</param>
        public void RenderBackground(bool isPressed, float blink)
        {
            background.alpha = (isPressed ? pressedAlpha : idleAlpha) + blinkAlpha * blink;
        }

        public void RenderNotes(IReadOnlyList<DisplayedNote> notes)
        {
            _leftStickNotePool.Begin();
            _rightStickNotePool.Begin();
            _leftStickHoldPool.Begin();
            _rightStickHoldPool.Begin();
            for (var i = 0; i < notes.Count; i++)
            {
                var note = notes[i];
                if (note.PaneType == paneType)
                {
                    var pool = note.StickType == StickType.LeftStick ? _leftStickNotePool : _rightStickNotePool;
                    var view = pool.Next();
                    view.rectTransform.anchoredPosition = new Vector2(GetX(note.StartPosition), 0);
                    view.color = note.IsMissed ? missedHoldColor : Color.white;

                    if (note.EndPosition.HasValue)
                    {
                        RenderHold(note, note.EndPosition.Value - note.StartPosition);
                    }
                }
            }

            _leftStickNotePool.End();
            _rightStickNotePool.End();
            _leftStickHoldPool.End();
            _rightStickHoldPool.End();
        }

        private void RenderHold(DisplayedNote note, float length)
        {
            var pool = note.StickType == StickType.LeftStick ? _leftStickHoldPool : _rightStickHoldPool;
            var view = pool.Next();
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
            _leftStickHitNotePool.Begin();
            _rightStickHitNotePool.Begin();
            for (var i = 0; i < hitNotes.Count; i++)
            {
                var note = hitNotes[i].Note;
                if (note.PaneType == paneType)
                {
                    var pool = note.StickType == StickType.LeftStick ? _leftStickHitNotePool : _rightStickHitNotePool;
                    var progress = Easing.CircOut(hitNotes[i].DisplayProgress);
                    var view = pool.Next();
                    view.rectTransform.anchoredPosition =
                        new Vector2(GetX(note.StartPosition), hitNoteRise * progress);
                    view.canvasRenderer.SetAlpha(1 - progress);
                }
            }

            _leftStickHitNotePool.End();
            _rightStickHitNotePool.End();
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

        // Notes come from the outside of the screen toward the center
        private float Direction => paneType == PaneType.LeftPane ? -1 : 1;

        private float GetX(float position)
        {
            return position * noteWidth * Direction;
        }
    }
}
