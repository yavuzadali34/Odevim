using UnityEngine;
using Entropy.Systems;

namespace Entropy.Environment
{
    /// <summary>
    /// Sahada toplanabilir itemlar (Odun, Kibrit, vs.) - 2D Uyumlu
    /// </summary>
    public class CollectableItem : MonoBehaviour
    {
        [Header("Item Data")]
        public ItemData itemData; // Inspector'dan Odun datasını atadın mı?
        public int amount = 1;

        [Header("VFX")]
        public GameObject collectVFX;
        public AudioClip collectSound;

        [Header("Settings")]
        public float bobSpeed = 2.0f;
        public float bobHeight = 0.1f;
        public bool rotateItem = false;

        private Vector3 _startPos;
        private AudioSource _audioSource;

        void Start()
        {
            _startPos = transform.position;
            _audioSource = GetComponent<AudioSource>();

            // --- DÜZELTME BURADA ---
            // Eskiden "GetComponent<Collider>()" yazıyordu (3D).
            // Şimdi "GetComponent<Collider2D>()" yaptık (2D).
            Collider2D col = GetComponent<Collider2D>();

            if (col != null)
            {
                col.isTrigger = true; // Kodla garantiye alıyoruz
            }
            else
            {
                // Eğer Collider unutulduysa konsola hata basar
                Debug.LogError("HATA: Bu objede BoxCollider2D yok! Lütfen Prefab'a ekle.");
            }
        }

        void Update()
        {
            // Süzülme efekti
            float newY = _startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(_startPos.x, newY, _startPos.z);
        }

        // Çarpışma olduğunda burası çalışır
        void OnTriggerEnter2D(Collider2D other)
        {
            // Debug satırı: Çarpışma oluyor mu görürelim
            // Debug.Log("Çarpışma algılandı: " + other.name);

            if (other.CompareTag("Player"))
            {
                Collect();
            }
        }

        private void Collect()
        {
            if (InventoryManager.Instance != null)
            {
                bool success = InventoryManager.Instance.AddItem(itemData, amount);

                if (success)
                {
                    Debug.Log($"<color=green>TOPLANDI: {itemData.itemName}</color>");

                    if (collectSound != null && _audioSource != null)
                        AudioSource.PlayClipAtPoint(collectSound, transform.position);

                    if (collectVFX != null)
                        Instantiate(collectVFX, transform.position, Quaternion.identity);

                    Destroy(gameObject); // Odunu sahneden sil
                }
            }
        }
    }
}