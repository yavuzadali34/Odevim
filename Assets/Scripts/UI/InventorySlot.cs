using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro için
using Entropy.Systems; // <-- ÝÞTE EKSÝK OLAN BU (ItemData burada yaþýyor)
// Eðer ItemData "Entropy" namespace'indeyse diye þunu da ekliyorum:
using Entropy;

namespace Entropy.UI
{
    public class InventorySlot : MonoBehaviour
    {
        public Image iconImage;
        public TextMeshProUGUI amountText;

        // Artýk ItemData'yý tanýyacak
        public void SetItem(ItemData item, int amount)
        {
            // BU SATIRI EKLE: Bakalým kod buraya kaç sayýsý ile geliyor?
            Debug.Log($"SLOT GÜNCELLENÝYOR: {item.itemName} için gelen sayý: {amount}");

            if (item != null)
            {
                iconImage.sprite = item.icon;
                iconImage.enabled = true;

                amountText.text = amount.ToString();
                // Görünür olduðundan emin olalým
                amountText.gameObject.SetActive(true);
                amountText.enabled = true;
            }
            else
            {
                ClearSlot();
            }
        }

        public void ClearSlot()
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
            amountText.text = "";
            amountText.enabled = false;
        }
    }
}