using UnityEngine;
using Entropy.Systems;

namespace Entropy.UI
{
    public class CraftingUI : MonoBehaviour
    {
        [Header("UI References")]
        public GameObject craftingPanel; // Eğer bir crafting penceremiz olursa buraya atarız

        // Singleton yapısı (Erişim kolaylığı için)
        public static CraftingUI Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            // Başlangıçta paneli kapalı tut (Eğer varsa)
            if (craftingPanel != null)
                craftingPanel.SetActive(false);
        }

        public void ToggleCraftingPanel()
        {
            if (craftingPanel != null)
            {
                bool isActive = !craftingPanel.activeSelf;
                craftingPanel.SetActive(isActive);
            }
        }

        // --- ESKİ HATALARI ÖNLEMEK İÇİN TEMİZLİK ---
        // Eski kodlar "AttemptCraft", "GetSuccessChance" gibi şeyler arıyordu.
        // Biz artık basit buton sistemi kullandığımız için o karmaşık kodlara ihtiyacımız yok.
        // O yüzden bu dosyanın içini sadeleştirdik.
    }
}