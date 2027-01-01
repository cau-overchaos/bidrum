using System;
using UnityEngine;
using UnityEngine.UI;

namespace BidrumStar.Playing
{
    /// <summary>One of the two lines in a pane, on which the notes of one stick move.</summary>
    [Serializable]
    internal class ChartPlayerLine
    {
        [SerializeField] private Image notePrefab;
        [Tooltip("The art starts at its left edge and is mirrored on the left pane")]
        [SerializeField] private Image holdPrefab;

        [Header("Art of the notes that both sticks hit at the same time")]
        [SerializeField] private Sprite simultaneousNoteSprite;
        [SerializeField] private Sprite simultaneousHoldSprite;

        [Header("Containers (placed at the center of the judgement line)")]
        [SerializeField] private RectTransform notes;
        [SerializeField] private RectTransform holds;
        [SerializeField] private RectTransform hitNotes;

        public ViewPool<Image> Notes { get; private set; }
        public ViewPool<Image> Holds { get; private set; }
        public ViewPool<Image> HitNotes { get; private set; }

        public void Initialize()
        {
            Notes = new ViewPool<Image>(notePrefab, notes);
            Holds = new ViewPool<Image>(holdPrefab, holds);
            HitNotes = new ViewPool<Image>(notePrefab, hitNotes);
        }

        public Sprite GetNoteSprite(DisplayedNote note)
        {
            return note.IsSimultaneous ? simultaneousNoteSprite : notePrefab.sprite;
        }

        public Sprite GetHoldSprite(DisplayedNote note)
        {
            return note.IsSimultaneous ? simultaneousHoldSprite : holdPrefab.sprite;
        }
    }
}
