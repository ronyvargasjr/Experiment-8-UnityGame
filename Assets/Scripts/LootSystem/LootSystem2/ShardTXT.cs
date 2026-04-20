using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShardTXT : MonoBehaviour
{
    public TextMeshProUGUI shardCountText;
    public float shardCount;

    private void OnEnable()
    {
        Shard3.OnShardCollected += IncrementShardCount;
    }

    private void OnDisable()
    {
        Shard3.OnShardCollected -= IncrementShardCount;
    }

    public void IncrementShardCount()
    {
        shardCount++;
        UpdateShardTXT();
    }

    public void UpdateShardTXT()
    {
        shardCountText.text = $"{shardCount}";
    }
}
