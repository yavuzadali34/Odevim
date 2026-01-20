using UnityEngine;
using UnityEngine.Tilemaps;

namespace Entropy.Systems
{
    public class TileManager : MonoBehaviour
    {
        public static TileManager Instance;

        [Header("Zemin Katmanlarý")]
        public Tilemap snowMap;    // Kar
        public Tilemap iceMap;     // Buz (Kaygan)
        public Tilemap normalMap;  // Toprak/Ev (Güvenli)
        // Ýleride buraya "WaterMap" de ekleyeceðiz

        private void Awake()
        {
            Instance = this;
        }

        // --- SORGULAMA SÝSTEMÝ ---

        // Verilen pozisyonda hangi zemin var?
        public string GetTileType(Vector3 worldPos)
        {
            Vector3Int gridPos = snowMap.WorldToCell(worldPos);

            // Katman sýrasýna göre kontrol et (En üstten alta)
            if (normalMap.HasTile(gridPos)) return "Normal";
            if (iceMap.HasTile(gridPos)) return "Ice";
            if (snowMap.HasTile(gridPos)) return "Snow";

            return "None";
        }

        // HIZ ETKÝSÝ (Movement Script'i bunu soracak)
        public float GetSpeedModifier(Vector3 worldPos)
        {
            string type = GetTileType(worldPos);
            switch (type)
            {
                case "Snow": return 0.5f;   // Kar çok yavaþlatýr (%50)
                case "Ice": return 1.3f;    // Buz kaydýrýr ve hýzlandýrýr (%130)
                case "Normal": return 1f;   // Normal hýz
                default: return 0.5f;       // Bilinmeyen yer kardýr
            }
        }

        // ISI ETKÝSÝ (PlayerStats Script'i bunu soracak)
        // Negatif deðerler üþütür, pozitif ýsýtýr.
        public float GetTempModifier(Vector3 worldPos)
        {
            string type = GetTileType(worldPos);
            switch (type)
            {
                case "Normal": return 2f;    // Ev/Toprak biraz ýsýtýr veya korur
                case "Snow": return -2f;     // Kar üþütür
                case "Ice": return -5f;      // Buz çok daha fazla üþütür (Soðuk çeker)
                default: return -1f;
            }
        }
    }
}