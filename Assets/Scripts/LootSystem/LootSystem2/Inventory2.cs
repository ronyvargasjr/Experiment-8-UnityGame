using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory2 : MonoBehaviour
{
    public List<Inventory2Item> inventory2 = new List<Inventory2Item>();
    private Dictionary<Shard, Inventory2Item> itemDictionary = new Dictionary<Shard, Inventory2Item>();

    private void OnEnable()
    {
        Shard2.OnGemCollected += Add;
    }

    private void OnDisable()
    {
        Shard2.OnGemCollected -= Add;
    }

    public void Add(Shard itemData)
    {
        if (itemDictionary.TryGetValue(itemData, out Inventory2Item item))
        {
            item.AddToCount();
            Debug.Log($"{item.itemData.shardType} total count is now {item.itemCount}");

        }
        else
        {
            Inventory2Item newShard = new Inventory2Item(itemData);
            inventory2.Add(newShard);
            itemDictionary.Add(itemData, newShard);
            Debug.Log($"Added {itemData.shardType} to the inventory for the firs time.");

        }
    }

    public void Remove(Shard itemData)
    {
        if (itemDictionary.TryGetValue(itemData, out Inventory2Item item))
        {
            item.RemoveFromCount();
            if (item.itemCount == 0)
            {
                inventory2.Remove(item);
                itemDictionary.Remove(itemData);
            }
        }
    }
}
