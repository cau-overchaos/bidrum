using System.Collections.Generic;
using System.Linq;
using BidrumStar.Inputs;
using BidrumStar.Songs;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BidrumStar.Selection
{
    /// <summary>
    /// Lets the player select a song and the level of its chart, and plays it. The list is circular.
    /// See <see cref="SongSelectionInput"/> for the controls.
    /// </summary>
    public class SongSelection : MonoBehaviour
    {
        private const string SongChartPlayerSceneName = "SongChartPlayer";

        /// <summary>The cards farther than this from the selected one are hidden.</summary>
        private const int VisibleDistance = 4;

        [Header("Prefabs")]
        [SerializeField] private SongCard songCardPrefab;
        [SerializeField] private LevelBadge levelBadgePrefab;

        [Header("Objects")]
        [SerializeField] private RectTransform songList;
        [SerializeField] private RectTransform levelList;
        [SerializeField] private TMP_Text songCounter;
        [SerializeField] private TMP_Text emptyMessage;

        [Header("Song list")]
        [Tooltip("Distance between the selected card and the next one")]
        [SerializeField] private float selectedCardSpacing = 440;
        [Tooltip("Distance between the other cards")]
        [SerializeField] private float cardSpacing = 370;
        [SerializeField] private float unselectedScale = 0.7f;
        [Tooltip("How fast the cards move")]
        [SerializeField] private float scrollSpeed = 14;

        [Header("Confirm effect")]
        [SerializeField] private float confirmScale = 1.1f;
        [SerializeField] private float confirmDuration = 0.3f;

        private readonly SongSelectionInput _input = new();
        private readonly List<SongCard> _cards = new();
        private readonly List<LevelBadge> _levelBadges = new();

        private KeyboardStickReader _stickReader;
        private List<SongData> _songs;
        private List<ChartData> _charts; // The charts of the selected song, sorted by the level
        private int _chartIndex;
        private int _scrollTarget; // Not limited to the number of the songs, because the list is circular
        private float _scroll;
        private bool _isConfirmed;
        private float _confirmedTime;

        private SongData SelectedSong => _songs[Modulo(_scrollTarget, _songs.Count)];

        private void Start()
        {
            _stickReader = new KeyboardStickReader();
            _songs = SongDataLoader.LoadAll();

            // If there are only a few songs, they're repeated to fill the list
            while (_songs.Count > 0 && _cards.Count <= VisibleDistance * 2)
            {
                foreach (var song in _songs)
                {
                    var card = Instantiate(songCardPrefab, songList);
                    card.SetSong(song);
                    _cards.Add(card);
                }
            }

            var isEmpty = _songs.Count == 0;
            emptyMessage.gameObject.SetActive(isEmpty);
            emptyMessage.text = $"There are no songs in\n{SongDataLoader.SongsDirectory}";
            songCounter.gameObject.SetActive(!isEmpty);
            if (!isEmpty)
            {
                SelectSong(0);
            }
        }

        private void Update()
        {
            if (_songs.Count == 0)
            {
                return;
            }

            if (!_isConfirmed)
            {
                ProcessInput();
            }
            else if (Time.unscaledTime - _confirmedTime >= confirmDuration)
            {
                enabled = false; // The scene is changed in the next frame
                SceneManager.LoadScene(SongChartPlayerSceneName);
            }

            _scroll = Mathf.Lerp(_scroll, _scrollTarget, 1 - Mathf.Exp(-scrollSpeed * Time.unscaledDeltaTime));
            RenderCards();
        }

        private void OnDestroy()
        {
            _stickReader?.Dispose();
        }

        private void ProcessInput()
        {
            var tick = Time.realtimeSinceStartupAsDouble * 1000;
            var (leftStick, rightStick) = _stickReader.Read(tick);
            switch (_input.Process(leftStick, rightStick, tick))
            {
                case SongSelectionCommand.PreviousSong:
                    SelectSong(_scrollTarget - 1);
                    break;
                case SongSelectionCommand.NextSong:
                    SelectSong(_scrollTarget + 1);
                    break;
                case SongSelectionCommand.LowerLevel:
                    SelectChart(_chartIndex - 1);
                    break;
                case SongSelectionCommand.HigherLevel:
                    SelectChart(_chartIndex + 1);
                    break;
                case SongSelectionCommand.Confirm when _charts.Count > 0:
                    Confirm();
                    break;
            }
        }

        private void SelectSong(int scrollTarget)
        {
            _scrollTarget = scrollTarget;
            songCounter.text = $"{Modulo(_scrollTarget, _songs.Count) + 1} / {_songs.Count}";

            _charts = SelectedSong.Charts.OrderBy(chart => chart.Level).ToList();
            while (_levelBadges.Count < _charts.Count)
            {
                _levelBadges.Add(Instantiate(levelBadgePrefab, levelList));
            }

            for (var i = 0; i < _levelBadges.Count; i++)
            {
                _levelBadges[i].gameObject.SetActive(i < _charts.Count);
            }

            SelectChart(0);
        }

        private void SelectChart(int index)
        {
            _chartIndex = Mathf.Clamp(index, 0, Mathf.Max(_charts.Count - 1, 0));
            for (var i = 0; i < _charts.Count; i++)
            {
                _levelBadges[i].Render(_charts[i], i == _chartIndex);
            }
        }

        private void Confirm()
        {
            GameContext.CurrentlyPlayingSongId = SelectedSong.Id;
            GameContext.CurrentlyPlayingSongChartLevel = _charts[_chartIndex].Level;
            _isConfirmed = true;
            _confirmedTime = Time.unscaledTime;
        }

        private void RenderCards()
        {
            var halfCount = _cards.Count / 2f;
            var confirmProgress = (Time.unscaledTime - _confirmedTime) / confirmDuration;
            var selectedScale = _isConfirmed ? Mathf.Lerp(confirmScale, 1, confirmProgress) : 1;

            for (var i = 0; i < _cards.Count; i++)
            {
                var offset = Mathf.Repeat(i - _scroll + halfCount, _cards.Count) - halfCount;
                var distance = Mathf.Abs(offset);
                if (distance > VisibleDistance)
                {
                    _cards[i].Hide();
                    continue;
                }

                var selection = Mathf.Clamp01(1 - distance);
                var x = Mathf.Min(distance, 1) * selectedCardSpacing + Mathf.Max(distance - 1, 0) * cardSpacing;
                _cards[i].Render(
                    new Vector2(Mathf.Sign(offset) * x, 0),
                    Mathf.Lerp(unselectedScale, selectedScale, selection),
                    selection);
            }
        }

        private static int Modulo(int value, int count) => (value % count + count) % count;
    }
}
