using UnityEngine;
using Entropy.Player; // PlayerInventory'ye ulaþmak için

namespace Entropy.Environment
{
    public class ItemPickup : MonoBehaviour
    {
        [Tooltip("Buraya 'Wood' veya 'Stone' yaz")]
        public string itemType;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            // Sadece Player dokunursa al
            if (collision.CompareTag("Player"))
            {
                PlayerInventory inventory = collision.GetComponent<PlayerInventory>();

                if (inventory != null)
                {
                    inventory.AddItem(itemType); // Envantere ekle
                    Destroy(gameObject); // Yerden sil
                }
            }
        }
    }
}