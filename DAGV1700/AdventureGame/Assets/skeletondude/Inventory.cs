using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events; // 1. Add this namespace

public class Inventory : MonoBehaviour
{
    public Dictionary<ItemData, int> items = new Dictionary<ItemData, int>();

    // 2. Add this event so UI can listen for changes
    public UnityEvent onInventoryChanged;

    public void AddItem(ItemData item, int amount = 1)
    {
        if (items.ContainsKey(item))
            items[item] += amount;
        else
            items.Add(item, amount);

        onInventoryChanged?.Invoke(); // 3. Notify UI
    }

    public bool HasItem(ItemData item, int amount = 1)
    {
        return items.ContainsKey(item) && items[item] >= amount;
    }

    public void RemoveItem(ItemData item, int amount = 1)
    {
        if (!HasItem(item, amount)) return;
        
        items[item] -= amount;
        if (items[item] <= 0) items.Remove(item);

        onInventoryChanged?.Invoke(); // 3. Notify UI
    }

    // 4. Helper for the UI to safely ask how many of an item we have
    public int GetItemCount(ItemData item)
    {
        return items.TryGetValue(item, out int count) ? count : 0;
    }
}