using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LootItem
{
    public GameObject itemPrefab;
    [Range(0f, 100f)] public float dropChance = 50f;
}

public class LootDropper : MonoBehaviour
{
    public List<LootItem> lootTable = new List<LootItem>();

    public void DropLoot()
    {
        foreach (var item in lootTable)
        {
            if (item.itemPrefab != null && Random.Range(0f, 100f) <= item.dropChance)
            {
                Vector2 randomOffset = Random.insideUnitCircle * 0.4f;
                Instantiate(item.itemPrefab, (Vector2)transform.position + randomOffset, Quaternion.identity);
            }
        }
    }
}