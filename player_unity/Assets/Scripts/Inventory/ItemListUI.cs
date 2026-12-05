using System.Collections.Generic;
using UnityEngine;

public class ItemListUI : MonoBehaviour
{
    [SerializeField] ItemEntryUI entryPrefab;
    [SerializeField] Transform contentParent;

    readonly List<GameObject> spawned = new List<GameObject>();

    // The manager we are listening to (null until it exists).
    PlayerDataManager subscribedManager;

    void OnEnable()
    {
        TrySubscribe();
        Refresh();
    }

    void OnDisable()
    {
        Unsubscribe();
    }

    void Update()
    {
        // PlayerDataManager may be created after this panel is enabled
        // (or replaced after a scene load), so keep the subscription current.
        if (subscribedManager != PlayerDataManager.Instance)
        {
            Unsubscribe();
            TrySubscribe();
            Refresh();
        }
    }

    void TrySubscribe()
    {
        PlayerDataManager manager = PlayerDataManager.Instance;
        if (manager == null || manager == subscribedManager) return;

        manager.OnInventoryChanged += Refresh;
        subscribedManager = manager;
    }

    void Unsubscribe()
    {
        if (subscribedManager != null)
            subscribedManager.OnInventoryChanged -= Refresh;

        subscribedManager = null;
    }

    void Refresh()
    {
        if (PlayerDataManager.Instance == null || PlayerDataManager.Instance.Data == null)
            return;

        Render(PlayerDataManager.Instance.Data.inventoryItemIds);
    }

    public void Render(List<Item> items)
    {
        Debug.Log("Rendering " + (items == null ? 0 : items.Count) + " items");

        foreach (var go in spawned)
            if (go != null) Destroy(go);
        spawned.Clear();

        if (items == null || entryPrefab == null || contentParent == null) return;

        foreach (Item item in items)
        {
            if (item == null) continue;

            ItemEntryUI entry = Instantiate(entryPrefab, contentParent);
            entry.Render(item);
            spawned.Add(entry.gameObject);
        }
    }
}
