using BidrumStar.Songs;
using UnityEngine;

namespace BidrumStar.Tutorial
{
    /// <summary>
    /// Moves the character and its speech balloon to the side where no notes come from, because the character stands in
    /// front of the note lanes.
    /// </summary>
    public class TutorialCharacter : MonoBehaviour
    {
        [Tooltip("What moves between the two sides. The picture should face right; it's mirrored on the right side.")]
        [SerializeField] private RectTransform character;
        [Tooltip("It should be placed for the character on the left. It's mirrored when the character is on the right.")]
        [SerializeField] private RectTransform balloon;
        [Tooltip("The text in the balloon")]
        [SerializeField] private RectTransform message;

        [Header("X position of the character")]
        [SerializeField] private float leftX = -690;
        [SerializeField] private float rightX = 690;

        [Tooltip("How long it takes to move to the other side, in seconds")]
        [SerializeField] private float moveDuration = 0.6f;

        private Vector2 _balloonPosition;
        private bool _isOnRight;
        private float _progress; // 0 on the left, 1 on the right

        private void Awake()
        {
            _balloonPosition = balloon.anchoredPosition;
        }

        private void Update()
        {
            var target = _isOnRight ? 1 : 0;
            _progress = Mathf.MoveTowards(_progress, target, Time.unscaledDeltaTime / moveDuration);
            character.anchoredPosition = new Vector2(
                Mathf.Lerp(leftX, rightX, Mathf.SmoothStep(0, 1, _progress)),
                character.anchoredPosition.y);

            // The character looks where it goes. When it arrives, it turns to the janggu and the balloon appears again.
            var hasArrived = Mathf.Approximately(_progress, target);
            var side = _isOnRight ? -1 : 1;
            character.localScale = new Vector3(hasArrived ? side : -side, 1, 1);
            balloon.gameObject.SetActive(hasArrived);
            balloon.anchoredPosition = new Vector2(side * _balloonPosition.x, _balloonPosition.y);
            balloon.localScale = new Vector3(side, 1, 1);
            message.localScale = new Vector3(side, 1, 1); // So that the text isn't mirrored
        }

        /// <summary>Makes room for the notes of a step. The character stays where it is if there are no notes.</summary>
        public void MakeRoom(TutorialStep step)
        {
            foreach (var chunk in step.Chart.Chunks)
            {
                if (chunk.Note != null)
                {
                    _isOnRight = chunk.Note.PaneType == PaneType.LeftPane;
                    return;
                }
            }
        }
    }
}
