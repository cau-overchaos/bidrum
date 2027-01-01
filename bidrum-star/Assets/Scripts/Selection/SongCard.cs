using BidrumStar.Playing;
using BidrumStar.Songs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BidrumStar.Selection
{
    /// <summary>Displays a song in the song list.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class SongCard : MonoBehaviour
    {
        [SerializeField] private Image border;
        [SerializeField] private ChartPlayerCoverImage coverImage;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text artist;
        [Tooltip("Covers the card to darken it when it's not selected")]
        [SerializeField] private Image dim;
        [SerializeField, Range(0, 1)] private float unselectedDim = 0.5f;
        [SerializeField] private Color normalBorderColor = Color.gray;
        [SerializeField] private Color selectedBorderColor = Color.white;

        private CanvasGroup _canvasGroup;
        private string _coverImageUrl;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        public void SetSong(SongData song)
        {
            title.text = song.Title;
            artist.text = song.Artist;
            _coverImageUrl = song.CoverImageUrl;
        }

        /// <param name="position">The position from the center of the list.</param>
        /// <param name="selection">1 if the song is selected, 0 if not, and between them while it's moving.</param>
        public void Render(Vector2 position, float scale, float selection, float opacity)
        {
            transform.localPosition = position;
            transform.localScale = Vector3.one * scale;
            _canvasGroup.alpha = opacity;
            border.color = Color.Lerp(normalBorderColor, selectedBorderColor, selection);
            var dimColor = dim.color;
            dimColor.a = Mathf.Lerp(unselectedDim, 0, selection);
            dim.color = dimColor;
            coverImage.Render(_coverImageUrl);
        }

        /// <summary>Hides the card and unloads its cover image.</summary>
        public void Hide()
        {
            _canvasGroup.alpha = 0;
            coverImage.Render(null);
        }
    }
}
