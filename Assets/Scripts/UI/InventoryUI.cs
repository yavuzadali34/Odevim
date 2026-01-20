using UnityEngine;
using TMPro; // TextMeshPro kullanıyorsan
// using UnityEngine.UI; // Normal Text kullanıyorsan bunu aç

namespace Entropy.UI
{
    public class InventoryUI : MonoBehaviour
    {
        [Header("Bağlantılar")]
        public GameObject inventoryPanel; // Açıp kapatacağımız Panel bu
        public Entropy.Player.PlayerInventory playerInventory;

        [Header("Text Alanları")]
        public TextMeshProUGUI woodText;
        public TextMeshProUGUI stoneText;
        public TextMeshProUGUI matchText;

        [Header("Ayarlar")]
        public KeyCode toggleKey = KeyCode.Tab; // Hangi tuşla açılsın?

        void Start()
        {
            // Oyun başlarken panel kapalı olsun istiyorsan:
            if (inventoryPanel != null)
                inventoryPanel.SetActive(false);
        }

        void Update()
        {
            // 1. TUŞ KONTROLÜ (Aç/Kapa)
            if (Input.GetKeyDown(toggleKey))
            {
                if (inventoryPanel != null)
                {
                    bool isActive = inventoryPanel.activeSelf;
                    inventoryPanel.SetActive(!isActive); // Açıksa kapat, kapalıysa aç
                }
            }

            // 2. SAYILARI GÜNCELLE (Sadece panel açıksa güncelle ki işlemciyi yormasın)
            if (inventoryPanel != null && inventoryPanel.activeSelf && playerInventory != null)
            {
                if (woodText) woodText.text = playerInventory.woodCount.ToString();
                if (stoneText) stoneText.text = playerInventory.stoneCount.ToString();
                if (matchText) matchText.text = playerInventory.matchCount.ToString();
            }
        }
    }
}