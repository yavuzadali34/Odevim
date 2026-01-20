using UnityEngine;
using UnityEngine.UI;
using Entropy.Systems; // TileManager için

namespace Entropy.AI
{
    public class DogStats : MonoBehaviour
    {
        [Header("Sağlık & Isı")]
        public float maxTemperature = 100f;
        public float currentTemperature;
        public float freezeSpeed = 5f; // Üşüme hızı (Sıfır olmasın!)

        [Header("UI")]
        public Slider dogHealthSlider; // Kafasındaki bar

        private DogAI dogAI;
        private bool isDead = false;

        void Start()
        {
            currentTemperature = maxTemperature;
            dogAI = GetComponent<DogAI>();

            // Slider Başlangıç Ayarı (Garanti Olsun)
            if (dogHealthSlider != null)
            {
                dogHealthSlider.minValue = 0;
                dogHealthSlider.maxValue = maxTemperature;
                dogHealthSlider.value = currentTemperature;
            }
        }

        void Update()
        {
            if (isDead) return; // Ölüyse işlem yapma

            // 1. Varsayılan Üşüme
            float tempChange = -freezeSpeed;

            // 2. Zemin Etkisi
            if (TileManager.Instance != null)
            {
                float groundEffect = TileManager.Instance.GetTempModifier(transform.position);

                if (groundEffect > 0)
                    tempChange = groundEffect; // Isın (Ev)
                else
                    tempChange += groundEffect; // Daha çok üşü (Kar/Buz)
            }

            // 3. Isıyı Uygula
            currentTemperature += tempChange * Time.deltaTime;
            currentTemperature = Mathf.Clamp(currentTemperature, 0, maxTemperature);

            // 4. Barı Güncelle
            if (dogHealthSlider != null)
            {
                dogHealthSlider.value = currentTemperature;
            }

            // 5. Ölüm Kontrolü
            if (currentTemperature <= 0)
            {
                Die();
            }
        }

        void Die()
        {
            isDead = true;
            Debug.Log("KÖPEK ÖLDÜ :(");

            // Yapay Zekayı Durdur
            if (dogAI != null) dogAI.enabled = false;

            // Hareketi Durdur (Kaymayı önle)
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Kinematic;
            }

            // Görsel Devrilme
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }
    }
}