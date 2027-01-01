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
    /// Lets the player select a song, and then the level of its chart, and plays it. The song list is circular.
    /// The settings can also be changed before selecting a level.
    /// If no chart is selected until the time is over, a random one is played.
    /// See <see cref="SongSelectionInput"/> for the controls.
    /// </summary>
    public class SongSelection : MonoBehaviour
    {
        /// <summary>The cards farther than this from the selected one are hidden.</summary>
        private const int VisibleDistance = 4;

        // The chart indexes of the choices at the left of the charts
        private const int BackIndex = -2;
        private const int SettingsIndex = -1;

        [Header("Prefabs")]
        [SerializeField] private SongCard songCardPrefab;
        [SerializeField] private LevelBadge levelBadgePrefab;

        [Header("Objects")]
        [SerializeField] private RectTransform songList;
        [SerializeField] private RectTransform levelList;
        [SerializeField] private TMP_Text header;
        [SerializeField] private TMP_Text songCounter;
        [SerializeField] private TMP_Text stage;
        [SerializeField] private TMP_Text emptyMessage;
        [SerializeField] private ChartPlaySettingsScreen settingsScreen;
        [Tooltip("Displayed over the settings too, because they share the time")]
        [SerializeField] private SelectionTimer timer;

        [Header("Song list")]
        [Tooltip("Distance between the selected card and the next one")]
        [SerializeField] private float selectedCardSpacing = 440;
        [Tooltip("Distance between the other cards")]
        [SerializeField] private float cardSpacing = 370;
        [SerializeField] private float unselectedScale = 0.7f;
        [Tooltip("How fast the cards move")]
        [SerializeField] private float scrollSpeed = 14;

        [Header("Level selection")]
        [Tooltip("Opacity of the other songs while selecting a level")]
        [SerializeField, Range(0, 1)] private float otherSongOpacity = 0.15f;
        [Tooltip("How fast the other songs fade")]
        [SerializeField] private float fadeSpeed = 14;

        [Header("Confirm effect")]
        [SerializeField] private float confirmScale = 1.1f;
        [SerializeField] private float confirmDuration = 0.3f;
        [Tooltip("Time to show the chart selected at random before it's played, in seconds")]
        [SerializeField] private float randomChartDuration = 1.5f;

        private readonly SongSelectionInput _input = new();
        private readonly List<SongCard> _cards = new();
        private readonly List<LevelBadge> _levelBadges = new();

        private LevelBadge _backBadge;
        private LevelBadge _settingsBadge;
        private KeyboardStickReader _stickReader;
        private List<SongData> _songs;
        private List<ChartData> _charts; // The charts of the selected song, sorted by the level
        private bool _isSelectingChart;
        private int _chartIndex;
        private int _scrollTarget; // Not limited to the number of the songs, because the list is circular
        private float _scroll;
        private float _otherSongOpacity = 1;
        private bool _isConfirmed; // Whether the chart is confirmed too
        private float _playTime; // When the confirmed chart is played
        private float _confirmedTime = float.NegativeInfinity; // When a song or a chart is confirmed last

        private SongData SelectedSong => _songs[Modulo(_scrollTarget, _songs.Count)];

        private void Start()
        {
            _stickReader = new KeyboardStickReader();
            _songs = SongDataLoader.LoadAll();
            stage.text = Texts.Get("stage", GameContext.CurrentStage, GameContext.StageMax);
            _backBadge = Instantiate(levelBadgePrefab, levelList);
            _backBadge.gameObject.SetActive(false);
            _settingsBadge = Instantiate(levelBadgePrefab, levelList);
            _settingsBadge.gameObject.SetActive(false);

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
            emptyMessage.text = Texts.Get("selection.no-songs", SongDataLoader.SongsDirectory);
            songCounter.gameObject.SetActive(!isEmpty);
            timer.gameObject.SetActive(!isEmpty);
            if (!isEmpty)
            {
                SelectSong(0);
                SetSelectingChart(false);
                timer.Restart();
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
                if (!_isConfirmed && timer.IsFinished)
                {
                    SelectRandomChart();
                }
            }
            else if (Time.unscaledTime >= _playTime)
            {
                enabled = false; // The scene is changed in the next frame
                SceneManager.LoadScene(SceneNames.SongChartPlayer);
            }

            _scroll = Mathf.Lerp(_scroll, _scrollTarget, 1 - Mathf.Exp(-scrollSpeed * Time.unscaledDeltaTime));
            _otherSongOpacity = Mathf.Lerp(
                _otherSongOpacity,
                _isSelectingChart ? otherSongOpacity : 1,
                1 - Mathf.Exp(-fadeSpeed * Time.unscaledDeltaTime));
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
            var command = _input.Process(leftStick, rightStick, tick);
            if (settingsScreen.IsOpen)
            {
                settingsScreen.Process(command);
                return;
            }

            switch (command)
            {
                case SongSelectionCommand.Left:
                    Move(-1);
                    break;
                case SongSelectionCommand.Right:
                    Move(1);
                    break;
                case SongSelectionCommand.Confirm:
                    Confirm();
                    break;
            }
        }

        private void Move(int direction)
        {
            if (_isSelectingChart)
            {
                // The list is circular, and it starts with the back button
                _chartIndex = Modulo(_chartIndex + direction - BackIndex, _charts.Count - BackIndex) + BackIndex;
                RenderLevels();
            }
            else
            {
                SelectSong(_scrollTarget + direction);
            }
        }

        private void Confirm()
        {
            if (!_isSelectingChart)
            {
                if (_charts.Count > 0)
                {
                    _confirmedTime = Time.unscaledTime;
                    SetSelectingChart(true);
                }
            }
            else if (_chartIndex == BackIndex)
            {
                SetSelectingChart(false);
            }
            else if (_chartIndex == SettingsIndex)
            {
                settingsScreen.Open();
            }
            else
            {
                ConfirmChart(confirmDuration);
            }
        }

        private void ConfirmChart(float delay)
        {
            GameContext.CurrentlyPlayingSongId = SelectedSong.Id;
            GameContext.CurrentlyPlayingSongChartLevel = _charts[_chartIndex].Level;
            timer.Stop();
            _isConfirmed = true;
            _confirmedTime = Time.unscaledTime;
            _playTime = _confirmedTime + delay;
        }

        /// <summary>Plays a random chart of the song if it's already confirmed, or of all songs otherwise.</summary>
        private void SelectRandomChart()
        {
            if (!_isSelectingChart)
            {
                // Every chart has the same chance, so a song with more charts is selected more often
                var songIndexes = Enumerable.Range(0, _songs.Count)
                    .SelectMany(i => Enumerable.Repeat(i, _songs[i].Charts.Count))
                    .ToList();
                if (songIndexes.Count == 0)
                {
                    return; // There's nothing to play
                }

                var songIndex = songIndexes[Random.Range(0, songIndexes.Count)];
                SelectSong(_scrollTarget + songIndex - Modulo(_scrollTarget, _songs.Count));
            }

            settingsScreen.Close();
            SetSelectingChart(true);
            _chartIndex = Random.Range(0, _charts.Count);
            RenderLevels();
            ConfirmChart(randomChartDuration);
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

            RenderLevels();
        }

        private void SetSelectingChart(bool isSelectingChart)
        {
            _isSelectingChart = isSelectingChart;
            _chartIndex = 0;
            header.text = Texts.Get(isSelectingChart ? "selection.select-difficulty" : "selection.select-song");
            _backBadge.gameObject.SetActive(isSelectingChart);
            _settingsBadge.gameObject.SetActive(isSelectingChart);
            RenderLevels();
        }

        private void RenderLevels()
        {
            _backBadge.RenderText(Texts.Get("level.back"), _chartIndex == BackIndex);
            _settingsBadge.RenderText(Texts.Get("settings.header"), _chartIndex == SettingsIndex);
            for (var i = 0; i < _charts.Count; i++)
            {
                _levelBadges[i].Render(_charts[i], _isSelectingChart && i == _chartIndex);
            }
        }

        private void RenderCards()
        {
            var halfCount = _cards.Count / 2f;
            var confirmProgress = (Time.unscaledTime - _confirmedTime) / confirmDuration;
            var selectedScale = Mathf.Lerp(confirmScale, 1, confirmProgress);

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
                    selection,
                    Mathf.Lerp(_otherSongOpacity, 1, selection));
            }
        }

        private static int Modulo(int value, int count) => (value % count + count) % count;
    }
}
