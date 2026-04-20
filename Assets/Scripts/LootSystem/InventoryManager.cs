using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    [SerializeField] public List<Shard> Shards = new List<Shard>();
    private void Awake()
    {
        Instance = this;
    }

    public void Add(Shard shard)
    {
        Shards.Add(shard);
    }

    public void Remove(Shard shard)
    {
        Shards.Remove(shard);
    }

    private void Update()
    {
        Debug.Log(Shards.Count);
    }
}
