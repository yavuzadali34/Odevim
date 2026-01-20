using UnityEngine;
using Entropy.Player; // PlayerStats'a eriþim
using Entropy.AI;     // DogStats'a eriþim (BU EKSÝKTÝ)

namespace Entropy.Systems
{
    public class HeatSource : MonoBehaviour
    {
        public float heatAmount = 10f; // Saniyede ýsýtma miktarý
        public float radius = 3f;      // Isýtma menzili

        void Update()
        {
            // Etraftaki her þeyi tara
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

            foreach (var hit in hits)
            {
                // 1. Player'ý Isýt
                PlayerStats player = hit.GetComponent<PlayerStats>();
                if (player != null)
                {
                    player.IncreaseTemperature(heatAmount * Time.deltaTime);
                }

                // 2. Köpeði Isýt
                DogStats dog = hit.GetComponent<DogStats>();
                if (dog != null)
                {
                    // Köpeðin ýsýsýný artýr (DogStats içinde public olmalý)
                    dog.currentTemperature += heatAmount * Time.deltaTime;
                }
            }
        }

        // Editörde kýrmýzý çember çiz (Alaný görmek için)
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}