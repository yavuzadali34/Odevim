using UnityEngine;

namespace Entropy.Player
{
    public class PlayerInventory : MonoBehaviour
    {
        [Header("Malzemeler")]
        public int woodCount = 0;   // Toplanan Odun
        public int stoneCount = 0;  // Toplanan Taþ
        public int matchCount = 0;  // Üretilen Kibrit

        [Header("Ayarlar")]
        public KeyCode craftKey = KeyCode.C; // Üretim Tuþu

        void Update()
        {
            // 'C' tuþuna basýnca Kibrit yapmayý dene
            if (Input.GetKeyDown(craftKey))
            {
                CraftMatch();
            }
        }

        public void CraftMatch()
        {
            // TARÝF: 1 Odun + 1 Taþ = 1 Kibrit
            if (woodCount >= 1 && stoneCount >= 1)
            {
                woodCount--;   // Malzemeyi harca
                stoneCount--;
                matchCount++;  // Ürünü ver

                Debug.Log($"<color=green>BAÞARILI! Kibrit Üretildi. (Kibrit Sayýsý: {matchCount})</color>");
            }
            else
            {
                Debug.Log($"<color=red>YETERSÝZ MALZEME! (1 Odun + 1 Taþ lazým)</color>");
            }
        }

        // Yerden eþya alýnca bu fonksiyon çalýþacak
        public void AddItem(string itemName)
        {
            if (itemName == "Wood")
            {
                woodCount++;
                Debug.Log("Odun toplandý.");
            }
            else if (itemName == "Stone")
            {
                stoneCount++;
                Debug.Log("Çakmaktaþý toplandý.");
            }
        }
    }
}