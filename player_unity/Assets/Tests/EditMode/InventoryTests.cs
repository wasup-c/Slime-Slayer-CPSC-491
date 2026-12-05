using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// SCRUM-97: Inventory UI/Logic tests
public class InventoryTests
{
    private const string PlayerDataManagerPrefabPath =
        "Assets/Prefabs/DataModels/PlayerDataManager.prefab";

    private GameObject managerObject;
    private PlayerDataManager manager;
    private ItemData potion;
    private ItemData sword;
    private int changeEvents;

    [SetUp]
    public void SetUp()
    {
        managerObject = new GameObject("PlayerDataManager");
        manager = managerObject.AddComponent<PlayerDataManager>();
        manager.InitData();

        potion = CreateItem("health_potion", "Health Potion", 5);
        sword = CreateItem("iron_sword", "Iron Sword", 1);

        changeEvents = 0;
        manager.OnInventoryChanged += CountChange;
    }

    [TearDown]
    public void TearDown()
    {
        manager.OnInventoryChanged -= CountChange;
        Object.DestroyImmediate(managerObject);
        Object.DestroyImmediate(potion);
        Object.DestroyImmediate(sword);
    }

    private void CountChange()
    {
        changeEvents++;
    }

    private static ItemData CreateItem(string id, string displayName, int maxStack)
    {
        ItemData item = ScriptableObject.CreateInstance<ItemData>();
        item.id = id;
        item.displayName = displayName;
        item.maxStack = maxStack;
        return item;
    }

    private int QuantityOf(ItemData itemData)
    {
        Item entry = manager.Data.inventoryItemIds.Find(i => i != null && i.data == itemData);
        return entry == null ? 0 : entry.quantity;
    }

    // ---------- Adding ----------

    [Test]
    public void AddItem_NewItem_CreatesEntry()
    {
        bool result = manager.AddItem(potion, 2);

        Assert.IsTrue(result);
        Assert.AreEqual(1, manager.Data.inventoryItemIds.Count);
        Assert.AreEqual(2, QuantityOf(potion));
    }

    [Test]
    public void AddItem_SameItem_StacksIntoOneEntry()
    {
        manager.AddItem(potion, 2);
        manager.AddItem(potion, 1);

        Assert.AreEqual(1, manager.Data.inventoryItemIds.Count);
        Assert.AreEqual(3, QuantityOf(potion));
    }

    [Test]
    public void AddItem_DifferentItems_CreatesSeparateEntries()
    {
        manager.AddItem(potion, 1);
        manager.AddItem(sword, 1);

        Assert.AreEqual(2, manager.Data.inventoryItemIds.Count);
    }

    [Test]
    public void AddItem_PastStackLimit_IsRejected()
    {
        manager.AddItem(potion, 4);

        bool result = manager.AddItem(potion, 2); // 4 + 2 > maxStack of 5

        Assert.IsFalse(result);
        Assert.AreEqual(4, QuantityOf(potion));
    }

    [Test]
    public void AddItem_ZeroOrNegativeAmount_IsRejected()
    {
        Assert.IsFalse(manager.AddItem(potion, 0));
        Assert.IsFalse(manager.AddItem(potion, -3));
        Assert.AreEqual(0, manager.Data.inventoryItemIds.Count);
    }

    [Test]
    public void AddItem_NullItem_IsRejected()
    {
        Assert.IsFalse(manager.AddItem(null, 1));
        Assert.AreEqual(0, manager.Data.inventoryItemIds.Count);
    }

    // ---------- Removing ----------

    [Test]
    public void RemoveItem_PartOfStack_ReducesQuantity()
    {
        manager.AddItem(potion, 3);

        bool result = manager.RemoveItem(potion, 1);

        Assert.IsTrue(result);
        Assert.AreEqual(2, QuantityOf(potion));
    }

    [Test]
    public void RemoveItem_WholeStack_RemovesEntry()
    {
        manager.AddItem(sword, 1);

        bool result = manager.RemoveItem(sword, 1);

        Assert.IsTrue(result);
        Assert.AreEqual(0, manager.Data.inventoryItemIds.Count);
    }

    [Test]
    public void RemoveItem_MoreThanOwned_IsRejected()
    {
        manager.AddItem(potion, 2);

        bool result = manager.RemoveItem(potion, 5);

        Assert.IsFalse(result);
        Assert.AreEqual(2, QuantityOf(potion));
    }

    [Test]
    public void RemoveItem_ItemNotOwned_IsRejected()
    {
        Assert.IsFalse(manager.RemoveItem(sword, 1));
    }

    // ---------- Ownership ----------

    [Test]
    public void HasItem_ReflectsOwnedQuantity()
    {
        manager.AddItem(potion, 3);

        Assert.IsTrue(manager.HasItem(potion, 3));
        Assert.IsFalse(manager.HasItem(potion, 4));
        Assert.IsFalse(manager.HasItem(sword, 1));
    }

    // ---------- Change notifications (UI refresh) ----------

    [Test]
    public void OnInventoryChanged_FiresOnSuccessfulAddAndRemove()
    {
        manager.AddItem(potion, 2);    // new entry
        manager.AddItem(potion, 1);    // quantity change only, same entry count
        manager.RemoveItem(potion, 1);

        Assert.AreEqual(3, changeEvents);
    }

    [Test]
    public void OnInventoryChanged_DoesNotFireOnRejectedChange()
    {
        manager.AddItem(potion, -1);
        manager.RemoveItem(sword, 1);
        manager.AddItem(null, 1);

        Assert.AreEqual(0, changeEvents);
    }

    // ---------- Display ----------

    [Test]
    public void FormatName_ShowsQuantityOnlyForStacks()
    {
        Assert.AreEqual("Health Potion x3", ItemEntryUI.FormatName("Health Potion", 3));
        Assert.AreEqual("Iron Sword", ItemEntryUI.FormatName("Iron Sword", 1));
        Assert.AreEqual("Unknown Item", ItemEntryUI.FormatName("", 1));
    }

    // ---------- Regression: empty inventory when starting from MainMenu ----------

    [Test]
    public void PlayerDataManagerPrefab_HasStartingItemsAssigned()
    {
        // MainMenu's PlayerDataManager instance becomes the singleton, so the
        // prefab itself (not just the Game scene copy) must carry starting items.
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerDataManagerPrefabPath);
        Assert.IsNotNull(prefab, "PlayerDataManager prefab not found");

        PlayerDataManager prefabManager = prefab.GetComponent<PlayerDataManager>();
        Assert.IsNotNull(prefabManager, "Prefab is missing PlayerDataManager component");

        SerializedObject serialized = new SerializedObject(prefabManager);
        Assert.IsNotNull(serialized.FindProperty("startingPotion").objectReferenceValue,
            "Prefab startingPotion is not assigned");
        Assert.IsNotNull(serialized.FindProperty("startingSword").objectReferenceValue,
            "Prefab startingSword is not assigned");
    }
}
