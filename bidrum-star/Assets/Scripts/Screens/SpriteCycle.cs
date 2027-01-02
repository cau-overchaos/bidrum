using UnityEngine;
using UnityEngine.UI;

namespace BidrumStar.Screens
{
    /// <summary>Displays pictures one by one in the order of the list, again and again.</summary>
    [RequireComponent(typeof(Image))]
    public class SpriteCycle : MonoBehaviour
    {
        [Tooltip("They should have the same size")]
        [SerializeField] private Sprite[] sprites;
        [Tooltip("How long each picture is displayed, in seconds")]
        [SerializeField] private float interval = 4;

        private Image _image;

        private void Awake()
        {
            _image = GetComponent<Image>();
        }

        private void Update()
        {
            _image.sprite = sprites[(int)(Time.unscaledTime / interval) % sprites.Length];
        }
    }
}
