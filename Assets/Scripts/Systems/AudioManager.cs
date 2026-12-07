using UnityEngine;

namespace EchoFault.Systems
{
    /// <summary>
    /// Lightweight, mute-capable audio foundation for ambient drone and gameplay SFX.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Sources")]
        [SerializeField] private AudioSource ambientSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Clips")]
        [SerializeField] private AudioClip ambientClip;
        [SerializeField] private AudioClip jumpClip;
        [SerializeField] private AudioClip landClip;
        [SerializeField] private AudioClip trapClip;
        [SerializeField] private AudioClip checkpointClip;
        [SerializeField] private AudioClip secretClip;
        [SerializeField] private AudioClip levelCompleteClip;

        [Header("Volume Settings")]
        [Range(0f, 1f)] [SerializeField] private float masterVolume = 0.8f;
        [Range(0f, 1f)] [SerializeField] private float ambientVolume = 0.25f;
        [SerializeField] private bool isMuted = false;

        public bool IsMuted => isMuted;
        public float MasterVolume => masterVolume;

        private void Awake()
        {
            if (ambientSource == null)
            {
                ambientSource = gameObject.AddComponent<AudioSource>();
                ambientSource.loop = true;
                ambientSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }

            ApplyVolume();

            if (ambientClip != null && !ambientSource.isPlaying)
            {
                ambientSource.clip = ambientClip;
                ambientSource.Play();
            }
        }

        public void SetMuted(bool muted)
        {
            isMuted = muted;
            ApplyVolume();
        }

        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            ApplyVolume();
        }

        private void ApplyVolume()
        {
            float effective = isMuted ? 0f : masterVolume;
            if (ambientSource != null)
            {
                ambientSource.volume = effective * ambientVolume;
            }

            if (sfxSource != null)
            {
                sfxSource.volume = effective;
            }
        }

        public void PlayJump() => PlaySfx(jumpClip, 0.7f);
        public void PlayLand() => PlaySfx(landClip, 0.65f);
        public void PlayTrap() => PlaySfx(trapClip, 0.8f);
        public void PlayCheckpoint() => PlaySfx(checkpointClip, 0.85f);
        public void PlaySecret() => PlaySfx(secretClip, 0.85f);
        public void PlayLevelComplete() => PlaySfx(levelCompleteClip, 0.9f);

        private void PlaySfx(AudioClip clip, float volumeScale)
        {
            if (isMuted || clip == null || sfxSource == null)
            {
                return;
            }

            sfxSource.PlayOneShot(clip, volumeScale * masterVolume);
        }
    }
}
