using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemEntryUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;

    public void Render(Item item)
    {
        if (item == null)
        {
            return;
        }

        int quantity = Mathf.Max(1, item.quantity);

        if (item.data != null)
        {
            if (nameText != null)
            {
                nameText.text = $"{item.data.displayName} x{quantity}";
            }

            if (descriptionText != null)
            {
                descriptionText.text = item.data.description;
            }

            if (icon != null)
            {
                icon.sprite = item.data.icon;
                icon.enabled = item.data.icon != null;
            }

            return;
        }

        // Keep support for older inventory items that do not use ItemData.
        if (nameText != null)
        {
            nameText.text = $"{item.itemName} x{quantity}";
        }

        if (descriptionText != null)
        {
            descriptionText.text =
                ItemDataManager.GetDescription(item.descriptionKey);
        }

        if (icon != null)
        {
            Sprite sprite = ItemIconLookup.GetIcon(item);
            icon.sprite = sprite;
            icon.enabled = sprite != null;
        }
    }
}