using UnityEngine;
using UnityEngine.UI;

namespace Entropy.UI
{
    public class VisualFeedback : MonoBehaviour
    {
        [Header("Ayarlar")]
        public Image frostOverlay; // Ekrana gelecek buzlu cam resmi
        public Image damageOverlay; // Can yanýnca çýkacak kýrmýzý efekt (Ýsteðe baðlý)

        [Header("Baðlantý")]
        public Entropy.Player.PlayerStats playerStats; // Bizim player scripti

        void Update()
        {
            if (playerStats == null || frostOverlay == null) return;

            // 1. Oraný Hesapla (1 = Dolu, 0 = Boþ)
            float healthPercent = playerStats.currentTemperature / playerStats.maxTemperature;

            // 2. Ters Orantý Kur (Can azsa, Opaklýk artsýn)
            // Can %100 ise -> Opaklýk 0 (Görünmez)
            // Can %0 ise   -> Opaklýk 1 (Tam Görünür)
            float alpha = 1f - healthPercent;

            // 3. Rengi Güncelle
            Color tempColor = frostOverlay.color;
            tempColor.a = alpha; // Sadece þeffaflýðý deðiþtir
            frostOverlay.color = tempColor;
        }
    }
}