using System.Collections.Generic;
using UnityEngine;

public class ItemListUI : MonoBehaviour
{
    [SerializeField] private ItemEntryUI entryPrefab;
    [SerializeField] private Transform contentParent;

    private readonly List<GameObject> spawned = new List<GameObject>();
    private PlayerDataManager subscribedManager;

    private void OnEnable()
    {
        SubscribeToCurrentManager();
        Refresh();
    }

    private void OnDisable()
    {
        UnsubscribeFromManager();
    }

    private void Update()
    {
        // The inventory panel can become active before the persistent
        // PlayerDataManager has finished loading. Subscribe once it appears.
        if (PlayerDataManager.Instance != subscribedManager)
        {
            SubscribeToCurrentManager();
            Refresh();
        }
    }

    private void SubscribeToCurrentManager()
    {
        UnsubscribeFromManager();

        subscribedManager = PlayerDataManager.Instance;

        if (subscribedManager != null)
        {
            subscribedManager.InventoryChanged += HandleInventoryChanged;
        }
    }

    private void UnsubscribeFromManager()
    {
        if (subscribedManager != null)
        {
            subscribedManager.InventoryChanged -= HandleInventoryChanged;
        }

        subscribedManager = null;
    }

    private void HandleInventoryChanged()
    {
        Refresh();
    }

    private void Refresh()
    {
        PlayerDataManager manager = PlayerDataManager.Instance;

        if (manager == null || manager.Data == null)
        {
            Render(null);
            return;
        }

        Render(manager.Data.inventoryItemIds);
    }

    public void Render(List<Item> items)
    {
        Debug.Log($"Rendering { (items == null ? 0 : items.Count) } items");

        foreach (GameObject entry in spawned)
        {
            if (entry != null)
            {
                Destroy(entry);
            }
        }

        spawned.Clear();

        if (items == null)
        {
            return;
        }

        if (entryPrefab == null || contentParent == null)
        {
            Debug.LogError(
                "ItemListUI needs both Entry Prefab and Content Parent assigned."
            );
            return;
        }

        foreach (Item item in items)
        {
            if (item == null)
            {
                continue;
            }

            ItemEntryUI entry = Instantiate(entryPrefab, contentParent);
            entry.Render(item);
            spawned.Add(entry.gameObject);
        }
    }
}