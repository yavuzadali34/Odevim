using System.Collections.Generic;
using UnityEngine;
using Entropy.Systems;

namespace Entropy.Systems
{
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        public Dictionary<ItemData, int> inventory = new Dictionary<ItemData, int>();

        // DÜZELTME 1: Hata veren scriptler küçük harfle "onInventoryChanged" arıyor.
        public System.Action onInventoryChanged;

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

        public bool AddItem(ItemData item, int amount)
        {
            if (item == null) return false;

            if (inventory.ContainsKey(item))
            {
                inventory[item] += amount;
            }
            else
            {
                inventory.Add(item, amount);
            }

            Debug.Log($"<color=green>ENVANTER: {item.itemName} ({inventory[item]})</color>");

            // UI güncellensin diye haber veriyoruz
            onInventoryChanged?.Invoke();

            return true;
        }

        public void RemoveItem(ItemData item, int amount)
        {
            if (inventory.ContainsKey(item))
            {
                inventory[item] -= amount;
                if (inventory[item] <= 0)
                {
                    inventory.Remove(item);
                }
                onInventoryChanged?.Invoke();
            }
        }

        public bool HasItem(ItemData item, int amount)
        {
            if (inventory.ContainsKey(item))
            {
                return inventory[item] >= amount;
            }
            return false;
        }

        // --- DÜZELTME 2: Crafting ve UI scriptlerinin aradığı eksik fonksiyon ---
        public int GetItemCount(ItemData item)
        {
            if (inventory.ContainsKey(item))
            {
                return inventory[item];
            }
            return 0;
        }
        // -----------------------------------------------------------------------

        // InventoryUI'ın istediği liste fonksiyonu
        public Dictionary<ItemData, int> GetAllItems()
        {
            return inventory;
        }
    }
}