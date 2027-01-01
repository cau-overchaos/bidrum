using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BidrumStar.Selection
{
    /// <summary>Displays a setting and its value in the settings.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class SettingCard : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text value;
        [SerializeField] private Color unselectedColor = Color.gray;
        [SerializeField] private Color selectedColor = Color.white;
        [SerializeField] private Color textColor = Color.white;
        [SerializeField] private Color selectedTextColor = Color.black;

        private CanvasGroup _canvasGroup;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        /// <param name="valueText">The value, or null if it has no value.</param>
        public void Render(string titleText, string valueText, bool isSelected, float opacity)
        {
            title.text = titleText;
            value.text = valueText;
            value.gameObject.SetActive(valueText != null);
            title.color = value.color = isSelected ? selectedTextColor : textColor;
            background.color = isSelected ? selectedColor : unselectedColor;
            _canvasGroup.alpha = opacity;
        }
    }
}
