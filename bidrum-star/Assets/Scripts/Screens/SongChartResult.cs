using BidrumStar.Selection;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BidrumStar.Screens
{
    /// <summary>
    /// Displays the result of <see cref="GameContext.LastPlayedChart"/>. When any key is pressed, it goes to the song
    /// selection, or to the game over if no stage is left.
    /// </summary>
    public class SongChartResult : MonoBehaviour
    {
        [SerializeField] private HitDrumPrompt prompt;
        [SerializeField] private TMP_Text stage;

        [Header("Song")]
        [SerializeField] private SongCard songCard;
        [SerializeField] private LevelBadge levelBadge;

        [Header("Result")]
        [SerializeField] private TMP_Text ppppPerfectCount;
        [SerializeField] private TMP_Text perfectCount;
        [SerializeField] private TMP_Text greatCount;
        [SerializeField] private TMP_Text goodCount;
        [SerializeField] private TMP_Text badCount;
        [SerializeField] private TMP_Text missCount;
        [SerializeField] private TMP_Text maxCombo;
        [SerializeField] private TMP_Text health;
        [SerializeField] private TMP_Text score;
        [SerializeField] private RankDisplay rank;

        private Vector2 _songCardPosition;
        private float _songCardScale;

        private void Start()
        {
            var played = GameContext.LastPlayedChart;
            if (played == null)
            {
                Debug.LogWarning("There's no result to display.");
                LoadScene(SceneNames.Title);
                return;
            }

            // The stage is already finished, so it isn't GameContext.CurrentStage
            stage.text = Texts.Get("stage", GameContext.StageMax - GameContext.StagesLeft, GameContext.StageMax);
            songCard.SetSong(played.Song);
            _songCardPosition = songCard.transform.localPosition;
            _songCardScale = songCard.transform.localScale.x;
            levelBadge.Render(played.Chart, isSelected: true);

            var result = played.Result;
            ppppPerfectCount.text = result.PPPPerfectCount.ToString();
            perfectCount.text = result.PerfectCount.ToString();
            greatCount.text = result.GreatCount.ToString();
            goodCount.text = result.GoodCount.ToString();
            badCount.text = result.BadCount.ToString();
            missCount.text = result.MissCount.ToString();
            maxCombo.text = result.MaxCombo.ToString();
            health.text = $"{result.Health} / {result.MaxHealth}";
            score.text = result.Score.ToString("N0");
            rank.Render(result);
        }

        private void Update()
        {
            songCard.Render(_songCardPosition, _songCardScale, selection: 1, opacity: 1);
            if (prompt.IsPressed)
            {
                LoadScene(GameContext.StagesLeft > 0 ? SceneNames.SongSelection : SceneNames.GameOver);
            }
        }

        private void LoadScene(string sceneName)
        {
            enabled = false; // The scene is changed in the next frame
            SceneManager.LoadScene(sceneName);
        }
    }
}
