using UnityEngine;
using Entropy.Systems;

namespace Entropy.Systems
{
    public class CraftingManager : MonoBehaviour
    {
        // --- İŞTE EKSİK OLAN VE HATAYI ÇÖZECEK KISIM ---
        public static CraftingManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        // -----------------------------------------------

        [Header("Gereksinimler")]
        public ItemData woodItem;       // Odun verisi
        public int woodCost = 3;        // Kaç odun?

        [Header("Sonuç")]
        public GameObject campfirePrefab; // Ateş objesi
        public Transform playerTransform; // Oyuncu

        public void CraftCampfire()
        {
            if (InventoryManager.Instance == null) return;

            // 1. Odun yeterli mi?
            if (InventoryManager.Instance.GetItemCount(woodItem) >= woodCost)
            {
                // 2. Odunları sil
                InventoryManager.Instance.RemoveItem(woodItem, woodCost);
                Debug.Log("<color=orange>ATEŞ YAKILDI!</color>");

                // 3. Ateşi oluştur
                SpawnCampfire();
            }
            else
            {
                Debug.Log($"<color=red>YETERLİ ODUN YOK! (Gereken: {woodCost})</color>");
            }
        }

        void SpawnCampfire()
        {
            if (campfirePrefab != null && playerTransform != null)
            {
                // Karakterin sağına doğru 1.5 birim ileriye koy
                Vector3 spawnPos = playerTransform.position + (Vector3.right * 1.5f);
                Instantiate(campfirePrefab, spawnPos, Quaternion.identity);
            }
        }
    }
}