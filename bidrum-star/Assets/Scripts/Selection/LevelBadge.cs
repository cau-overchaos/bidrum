using System;
using BidrumStar.Songs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BidrumStar.Selection
{
    /// <summary>Displays a choice of the level list: the level of a chart, or going back.</summary>
    public class LevelBadge : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Color unselectedColor = Color.gray;
        [SerializeField] private Color selectedTextColor = Color.black;
        [SerializeField] private Color easyColor = Color.green;
        [SerializeField] private Color normalColor = Color.cyan;
        [SerializeField] private Color hardColor = Color.yellow;
        [SerializeField] private Color veryHardColor = Color.red;
        [SerializeField] private Color backColor = Color.white;

        public void Render(ChartData chart, bool isSelected)
        {
            var (text, color) = chart.LevelCategory switch
            {
                LevelCategory.Easy => ("EASY", easyColor),
                LevelCategory.Normal => ("NORMAL", normalColor),
                LevelCategory.Hard => ("HARD", hardColor),
                LevelCategory.VeryHard => ("VERY HARD", veryHardColor),
                _ => throw new ArgumentOutOfRangeException(nameof(chart)),
            };
            Render($"{text}  {chart.Level}", color, isSelected);
        }

        public void RenderBack(bool isSelected)
        {
            Render("BACK", backColor, isSelected);
        }

        private void Render(string text, Color color, bool isSelected)
        {
            label.text = text;
            label.color = isSelected ? selectedTextColor : color;
            background.color = isSelected ? color : unselectedColor;
        }
    }
}
