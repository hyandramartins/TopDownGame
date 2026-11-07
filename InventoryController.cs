using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance { get; private set; }
    private ItemDictionary itemDictionary;
    private int minDropDistance = 1;
    private int maxDropDistance = 3;

    public GameObject inventoryPage;
    public GameObject slotPrefab;
    public GameObject hotbar;
    public int slotAmount;

    public GameObject[] itemsPrefabs;
    Dictionary<int, int> itemsCountCache = new();

    public event Action OnInventoryChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    void Start()
    {

        itemDictionary = FindAnyObjectByType<ItemDictionary>();

        // for(int i = 0; i <= slotAmount - 1; i++)
        // {
        //     Slot slot = Instantiate(slotPrefab, inventoryPage.transform).GetComponent<Slot>();
        //     if (i < itemsPrefabs.Length)
        //     {
        //         GameObject item = Instantiate(itemsPrefabs[i], slot.transform);
        //         item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        //         slot.currentItem = item;
        //     }
        // }
        RebuildItemCounts();
    }

    public void RebuildItemCounts()
    {
        itemsCountCache.Clear();
        foreach (Transform slotTransform in inventoryPage.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if (item != null)
                {
                    itemsCountCache[item.ID] = itemsCountCache.GetValueOrDefault(item.ID, 0) + item.amount;
                }
            }

        }

        foreach (Transform slotTransform in hotbar.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if (item != null)
                {
                    itemsCountCache[item.ID] = itemsCountCache.GetValueOrDefault(item.ID, 0) + item.amount;
                }
            }

        }

        OnInventoryChanged?.Invoke();
    }

    public Dictionary<int, int> GetItemCounts() => itemsCountCache;

    public bool AddItem(GameObject itemPrefab)
    {
        Item itemAdd = itemPrefab.GetComponent<Item>();
        if (itemAdd == null) return false;

        foreach (Transform child in inventoryPage.transform)
        {
            Slot slot = child.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Item slotItem = slot.currentItem.GetComponent<Item>();
                if (slotItem != null && slotItem.ID == itemAdd.ID)
                {
                    //Same item, stack them
                    slotItem.AddToStack();
                    RebuildItemCounts();
                    return true;
                }
            }
        }

        foreach (Transform child in inventoryPage.transform)
        {
            Slot slot = child.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject item = Instantiate(itemPrefab, child);
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = item;
                RebuildItemCounts();
                return true;
            }
        }
        Debug.Log("Full inventory!!");
        return false;
    }

    public List<SaveDataInventory> GetInventoryItems()
    {
        List<SaveDataInventory> dataInventory = new List<SaveDataInventory>();
        foreach (Transform child in inventoryPage.transform)
        {
            Slot slot = child.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                //dataInventory.Add(new SaveDataInventory { itemID = item.ID, slotIndex = child.GetSiblingIndex()});
                SaveDataInventory data = new SaveDataInventory();
                data.itemID = item.ID;
                data.slotIndex = child.GetSiblingIndex();
                data.amount = item.amount;
                dataInventory.Add(data);
            }
        }
        return dataInventory;
    }

    public void SetInventoryItems(List<SaveDataInventory> saveDataInventory)
    {
        foreach (Transform child in inventoryPage.transform)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i <= slotAmount - 1; i++)
        {
            Instantiate(slotPrefab, inventoryPage.transform);
        }
        foreach (SaveDataInventory data in saveDataInventory)
        {
            if (data.slotIndex < slotAmount)
            {
                Slot slot = inventoryPage.transform.GetChild(data.slotIndex).GetComponent<Slot>();
                GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID);
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slot.transform);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                    Item itemComponent = item.GetComponent<Item>();
                    if (itemComponent != null && data.amount > 1)
                    {
                        itemComponent.amount = data.amount;
                        itemComponent.UpdateQuantityDisplay();
                    }

                    slot.currentItem = item;
                }
            }
        }
        RebuildItemCounts();
    }

    public void RemoveItemFromInventory(int itemID, int amountToRemove)
    {
        foreach (Transform slotTransform in inventoryPage.transform)
        {
            if (amountToRemove <= 0) break;

            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();

                if (item != null && item.ID == itemID)
                {
                    int removed = Mathf.Min(amountToRemove, item.amount);
                    item.RemoveFromStack(removed);
                    amountToRemove -= removed;

                    if (item.amount == 0)
                    {
                        Destroy(slot.currentItem);
                        slot.currentItem = null;
                    }
                }
            }
        }

        foreach (Transform slotTransform in hotbar.transform)
        {
            if (amountToRemove <= 0) break;

            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();

                if (item != null && item.ID == itemID)
                {
                    int removed = Mathf.Min(amountToRemove, item.amount);
                    item.RemoveFromStack(removed);
                    amountToRemove -= removed;

                    if (item.amount == 0)
                    {
                        Destroy(slot.currentItem);
                        slot.currentItem = null;
                    }
                }
            }
        }

        RebuildItemCounts();
    }

    public void DropItemFromEnemy(int itemID, Transform enemyTransform)
    {
        int randomAmount = UnityEngine.Random.Range(0, 2);
        GameObject itemPrefab = itemDictionary.GetItemPrefab(itemID);
        if (itemPrefab != null)
        {
            while (randomAmount > 0)
            {
                //Random drop position
                Vector2 dropOffset = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(minDropDistance, maxDropDistance);
                Vector2 dropPosition = (Vector2)enemyTransform.position + dropOffset;
                //Instantiate drop item
                GameObject dropItem = Instantiate(itemPrefab, dropPosition, Quaternion.identity);

                dropItem.GetComponent<BounceEffect>().StartBounce();
                randomAmount--;
            }
        }
    }

    public bool IsCoin(int itemID)
    {
        if (itemID == 0)
            return true;
        else
        return false;
    }
}
