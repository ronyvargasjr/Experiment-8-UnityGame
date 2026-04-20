using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Shard2 : MonoBehaviour, ICollectible
{
    public static event HandleGemCollected OnGemCollected;
    public delegate void HandleGemCollected(Shard itemData);
    public Shard shardData;



    public void Collect()
    {
        Debug.Log("Collected!");
        Destroy(gameObject);
        OnGemCollected?.Invoke(shardData);
    }
}
