using System;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance { get; private set; }

    public PlayerData Data { get; private set; }

    [Header("Starting Inventory")]
    [SerializeField] private ItemData startingPotion;
    [SerializeField] private ItemData startingSword;

    private bool data_initialized;

    public event Action InventoryChanged;

    private void Awake()
    {
        // Keep the first manager that loads. It persists between scenes.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitData();
        AddStartingItems();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void AddStartingItems()
    {
        if (startingPotion != null)
        {
            AddItem(startingPotion, 3);
        }
        else
        {
            Debug.LogWarning(
                "PlayerDataManager: Starting Potion is not assigned on this prefab."
            );
        }

        if (startingSword != null)
        {
            AddItem(startingSword, 1);
        }
        else
        {
            Debug.LogWarning(
                "PlayerDataManager: Starting Sword is not assigned on this prefab."
            );
        }
    }

    public void InitData()
    {
        if (data_initialized && Data != null)
        {
            return;
        }

        Data = new PlayerData();
        data_initialized = true;
    }

    public bool HasItem(ItemData itemData, int amount = 1)
    {
        if (Data == null ||
            Data.inventoryItemIds == null ||
            itemData == null ||
            amount <= 0)
        {
            return false;
        }

        int total = 0;

        foreach (Item item in Data.inventoryItemIds)
        {
            if (item == null || item.data != itemData || item.quantity < 0)
            {
                continue;
            }

            total += item.quantity;

            if (total >= amount)
            {
                return true;
            }
        }

        return false;
    }

    public bool AddItem(ItemData itemData, int amount)
    {
        if (Data == null ||
            Data.inventoryItemIds == null ||
            itemData == null ||
            amount <= 0 ||
            itemData.maxStack < 1)
        {
            Debug.LogWarning("Inventory: Invalid AddItem request.");
            return false;
        }

        Item existing = Data.inventoryItemIds.Find(
            item => item != null && item.data == itemData
        );

        if (existing != null)
        {
            if (existing.quantity < 0 ||
                existing.quantity > itemData.maxStack ||
                amount > itemData.maxStack - existing.quantity)
            {
                Debug.LogWarning("Inventory: Addition exceeds stack limit.");
                return false;
            }

            existing.quantity += amount;
        }
        else
        {
            if (amount > itemData.maxStack)
            {
                Debug.LogWarning("Inventory: Addition exceeds stack limit.");
                return false;
            }

            Data.inventoryItemIds.Add(new Item(itemData, amount));
        }

        Debug.Log($"Inventory: Added {amount} {itemData.displayName}");
        InventoryChanged?.Invoke();
        return true;
    }

    public bool RemoveItem(ItemData itemData, int amount)
    {
        if (Data == null ||
            Data.inventoryItemIds == null ||
            itemData == null ||
            amount <= 0)
        {
            Debug.LogWarning("Inventory: Invalid RemoveItem request.");
            return false;
        }

        Item existing = Data.inventoryItemIds.Find(
            item => item != null && item.data == itemData
        );

        if (existing == null ||
            existing.quantity < amount ||
            existing.quantity < 0)
        {
            Debug.LogWarning("Inventory: Insufficient item quantity.");
            return false;
        }

        existing.quantity -= amount;

        if (existing.quantity == 0)
        {
            Data.inventoryItemIds.Remove(existing);
        }

        Debug.Log($"Inventory: Removed {amount} {itemData.displayName}");
        InventoryChanged?.Invoke();
        return true;
    }

    public bool TrySetPlayerLevel(int newLevel)
    {
        if (newLevel < 1)
        {
            Debug.LogWarning($"Invalid player level: {newLevel}");
            return false;
        }

        if (Data == null)
        {
            InitData();
        }

        Data.level = newLevel;
        return true;
    }
}