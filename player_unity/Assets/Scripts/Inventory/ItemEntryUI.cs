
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
            return;

        // Prefer ItemData assets
        if (item.data != null)
        {
            nameText.text = FormatName(item.data.displayName, item.quantity);
            descriptionText.text = item.data.description;

            icon.sprite = item.data.icon;
            icon.enabled = item.data.icon != null;

            return;
        }

        // Temporary legacy fallback
        nameText.text = FormatName(item.itemName, item.quantity);

        descriptionText.text =
            ItemDataManager.GetDescription(item.descriptionKey);

        Sprite sprite = ItemIconLookup.GetIcon(item);

        icon.sprite = sprite;
        icon.enabled = sprite != null;
    }

    // Shows "Health Potion x3" for stacks, plain name for a single item.
    public static string FormatName(string displayName, int quantity)
    {
        string name = string.IsNullOrEmpty(displayName) ? "Unknown Item" : displayName;
        return quantity > 1 ? $"{name} x{quantity}" : name;
    }
}
