using System;
using UnityEngine;

public class RegionItems : MonoBehaviour
{
    private Item[] items;
    void Awake()
    {
        items = GetComponentsInChildren<Item>(true);
    }

    public void ResetItems()
    {
        foreach (Item item in items)
        {
            item.gameObject.SetActive(true);
        }
    }
}
