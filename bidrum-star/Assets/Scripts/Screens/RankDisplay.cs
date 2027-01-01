using System;
using BidrumStar.Judgement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BidrumStar.Screens
{
    /// <summary>Displays the rank of a result, or the rush if the song was played at another speed.</summary>
    public class RankDisplay : MonoBehaviour
    {
        [SerializeField] private Image image;

        [Tooltip("The speed of the song, displayed only with the rush")]
        [SerializeField] private TMP_Text rushText;

        [Header("Sprites")]
        [SerializeField] private Sprite sssPlusSprite;
        [SerializeField] private Sprite sssSprite;
        [SerializeField] private Sprite ssPlusSprite;
        [SerializeField] private Sprite ssSprite;
        [SerializeField] private Sprite sPlusSprite;
        [SerializeField] private Sprite sSprite;
        [SerializeField] private Sprite aPlusSprite;
        [SerializeField] private Sprite aSprite;
        [SerializeField] private Sprite bSprite;
        [SerializeField] private Sprite cSprite;
        [SerializeField] private Sprite dSprite;
        [SerializeField] private Sprite eSprite;
        [SerializeField] private Sprite fSprite;
        [SerializeField] private Sprite rushSprite;

        public void Render(ChartGameResult result)
        {
            image.enabled = result.IsRush || result.Rank.HasValue;
            if (result.IsRush)
            {
                image.sprite = rushSprite;
            }
            else if (result.Rank.HasValue)
            {
                image.sprite = GetSprite(result.Rank.Value);
            }

            rushText.gameObject.SetActive(result.IsRush);
            rushText.text = FormattableString.Invariant($"x{result.Rush:0.0}");
        }

        private Sprite GetSprite(Rank rank)
        {
            return rank switch
            {
                Rank.SSSPlus => sssPlusSprite,
                Rank.SSS => sssSprite,
                Rank.SSPlus => ssPlusSprite,
                Rank.SS => ssSprite,
                Rank.SPlus => sPlusSprite,
                Rank.S => sSprite,
                Rank.APlus => aPlusSprite,
                Rank.A => aSprite,
                Rank.B => bSprite,
                Rank.C => cSprite,
                Rank.D => dSprite,
                Rank.E => eSprite,
                Rank.F => fSprite,
                _ => throw new ArgumentOutOfRangeException(nameof(rank), rank, null),
            };
        }
    }
}
