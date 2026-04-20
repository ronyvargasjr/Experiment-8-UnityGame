using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Shard3 : MonoBehaviour, ICollectible
{
    public static event Action OnShardCollected;
    public void Collect()
    {
        Debug.Log("Collected!");
        Destroy(gameObject);
        OnShardCollected?.Invoke();
    }
}
