using UnityEngine;

namespace Entropy.Systems
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        [Header("Ses Kaynaklarý (Speakers)")]
        public AudioSource musicSource; // Arka plan (Rüzgar)
        public AudioSource sfxSource;   // Efektler (Adým, Havlama)

        [Header("Ses Klipleri (Dosyalar)")]
        public AudioClip windBackground;
        public AudioClip fireCrackling;
        public AudioClip footStep;
        public AudioClip dogBark;

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        void Start()
        {
            // Oyun baþlar baþlamaz Rüzgar sesi çalsýn
            PlayWind();
        }

        public void PlayWind()
        {
            if (windBackground != null && musicSource != null)
            {
                musicSource.clip = windBackground;
                musicSource.loop = true; // Sürekli çalsýn
                musicSource.Play();
            }
        }

        public void PlaySFX(AudioClip clip)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip);
            }
        }
    }
}