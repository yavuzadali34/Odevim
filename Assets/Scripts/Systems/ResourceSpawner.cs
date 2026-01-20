using UnityEngine;
using Entropy.Systems; // TileManager'a sormak için

namespace Entropy.Systems
{
    public class ResourceSpawner : MonoBehaviour
    {
        [Header("Neler Doğacak?")]
        public GameObject woodPrefab;  // Odun Prefabı
        public GameObject stonePrefab; // Taş Prefabı

        [Header("Ayarlar")]
        public int woodCount = 10;     // Kaç odun olsun?
        public int stoneCount = 5;     // Kaç taş olsun?

        [Header("Alanı Belirle")]
        public Vector2 minPosition;    // Haritanın sol alt köşesi
        public Vector2 maxPosition;    // Haritanın sağ üst köşesi

        void Start()
        {
            SpawnResources();
        }

        void SpawnResources()
        {
            // Odunları Dağıt
            for (int i = 0; i < woodCount; i++)
            {
                SpawnItem(woodPrefab);
            }

            // Taşları Dağıt
            for (int i = 0; i < stoneCount; i++)
            {
                SpawnItem(stonePrefab);
            }
        }

        void SpawnItem(GameObject prefab)
        {
            int attempts = 0;
            bool placed = false;

            // Uygun yer bulana kadar dene (Max 10 deneme, sonsuz döngü olmasın)
            while (!placed && attempts < 10)
            {
                // Rastgele bir konum seç
                float x = Random.Range(minPosition.x, maxPosition.x);
                float y = Random.Range(minPosition.y, maxPosition.y);
                Vector3 randomPos = new Vector3(x, y, 0);

                // Zemin Kontrolü: Suya veya Buza koyma!
                if (TileManager.Instance != null)
                {
                    string tile = TileManager.Instance.GetTileType(randomPos);

                    // Sadece karda veya normal toprakta doğsun
                    if (tile != "Water" && tile != "Ice" && tile != "None")
                    {
                        Instantiate(prefab, randomPos, Quaternion.identity);
                        placed = true;
                    }
                }
                else
                {
                    // TileManager yoksa direkt koy (Test amaçlı)
                    Instantiate(prefab, randomPos, Quaternion.identity);
                    placed = true;
                }
                attempts++;
            }
        }

        // Editörde alanı çiz (Kare şeklinde görelim)
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Vector3 center = (minPosition + maxPosition) / 2;
            Vector3 size = maxPosition - minPosition;
            Gizmos.DrawWireCube(center, size);
        }
    }
}