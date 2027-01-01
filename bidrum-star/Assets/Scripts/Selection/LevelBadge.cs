using System;
using BidrumStar.Songs;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace BidrumStar.Selection
{
    /// <summary>Displays a choice of the level list: the level of a chart, or a text such as going back.</summary>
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
        [FormerlySerializedAs("backColor")]
        [SerializeField] private Color textColor = Color.white;

        public void Render(ChartData chart, bool isSelected)
        {
            var (textKey, color) = chart.LevelCategory switch
            {
                LevelCategory.Easy => ("level.easy", easyColor),
                LevelCategory.Normal => ("level.normal", normalColor),
                LevelCategory.Hard => ("level.hard", hardColor),
                LevelCategory.VeryHard => ("level.very-hard", veryHardColor),
                _ => throw new ArgumentOutOfRangeException(nameof(chart)),
            };
            Render($"{Texts.Get(textKey)}  {chart.Level}", color, isSelected);
        }

        public void RenderText(string text, bool isSelected)
        {
            Render(text, textColor, isSelected);
        }

        private void Render(string text, Color color, bool isSelected)
        {
            label.text = text;
            label.color = isSelected ? selectedTextColor : color;
            background.color = isSelected ? color : unselectedColor;
        }
    }
}
