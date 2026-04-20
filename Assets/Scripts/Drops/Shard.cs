using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Shard", menuName = "ScriptableObjects/Shard")]
public class Shard : ScriptableObject
{

    public string shardType;
    public Sprite shardSprite;

    public int shardValue;
    public int shardCount;
}
