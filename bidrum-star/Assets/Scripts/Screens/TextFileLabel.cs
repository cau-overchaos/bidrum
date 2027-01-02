using TMPro;
using UnityEngine;

namespace BidrumStar.Screens
{
    /// <summary>Displays the content of a text file. Edit the file to change the text.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public class TextFileLabel : MonoBehaviour
    {
        [SerializeField] private TextAsset file;

        private void Awake()
        {
            GetComponent<TMP_Text>().text = file.text.Trim();
        }
    }
}
