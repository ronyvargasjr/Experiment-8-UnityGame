using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class Inventory2Item
{
    public Shard itemData;
    public int itemCount;

    public Inventory2Item(Shard item)
    {
        itemData = item;
        AddToCount();
    }

    public void AddToCount()
    {
        itemCount++;
    }

    public void RemoveFromCount()
    {
        itemCount--;
    }
}
