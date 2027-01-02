using BidrumStar.Inputs;
using UnityEngine;

namespace BidrumStar.Playing
{
    /// <summary>Plays the sound of the janggu when the sticks hit it. It doesn't matter which pane is hit.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class HitSoundPlayer : MonoBehaviour
    {
        // The clips shouldn't start with silence, or they're heard late
        [Tooltip("Kung: the left stick")]
        [SerializeField] private AudioClip leftStickClip;
        [Tooltip("Deok: the right stick")]
        [SerializeField] private AudioClip rightStickClip;
        [Tooltip("Deong: both sticks at once")]
        [SerializeField] private AudioClip bothSticksClip;
        [SerializeField, Range(0, 1)] private float volume = 0.8f;

        private AudioSource _source;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
        }

        /// <summary>Plays a sound if a stick has just hit a pane. Call this every frame.</summary>
        public void Process(StickInput? leftStick, StickInput? rightStick)
        {
            var isLeftHit = leftStick?.Type == StickInputType.KeyDown;
            var isRightHit = rightStick?.Type == StickInputType.KeyDown;
            if (!isLeftHit && !isRightHit)
            {
                return;
            }

            // If the other stick hits a bit later, its sound is just added, because waiting for it delays the sound
            var clip = isLeftHit && isRightHit ? bothSticksClip : isLeftHit ? leftStickClip : rightStickClip;
            _source.PlayOneShot(clip, volume);
        }
    }
}
