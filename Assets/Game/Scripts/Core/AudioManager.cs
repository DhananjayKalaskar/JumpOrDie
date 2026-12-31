using UnityEngine;

namespace JumpOrDie.Game
{
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioClip music;
        [SerializeField] private AudioClip jump;
        [SerializeField] private AudioClip land;
        [SerializeField] private AudioClip crack;
        [SerializeField] private AudioClip fall;
        [SerializeField] private AudioClip repair;
        [SerializeField] private AudioClip gameOver;
        [SerializeField] private AudioClip newBest;
        [SerializeField] private AudioClip button;

        private AudioSource musicSource;
        private AudioSource effectsSource;

        private void Awake()
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            effectsSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
            effectsSource.playOnAwake = false;
            effectsSource.spatialBlend = 0f;
        }

        public void StartMusic()
        {
            if (music == null || musicSource.isPlaying)
            {
                return;
            }

            musicSource.clip = music;
            musicSource.Play();
        }

        public void PlayJump() => PlayOneShot(jump);
        public void PlayLand() => PlayOneShot(land);
        public void PlayCrack() => PlayOneShot(crack);
        public void PlayFall() => PlayOneShot(fall);
        public void PlayRepair() => PlayOneShot(repair);
        public void PlayGameOver() => PlayOneShot(gameOver);
        public void PlayNewBest() => PlayOneShot(newBest);
        public void PlayButton() => PlayOneShot(button);

        private void PlayOneShot(AudioClip clip)
        {
            if (clip != null)
            {
                effectsSource.PlayOneShot(clip);
            }
        }
    }
}