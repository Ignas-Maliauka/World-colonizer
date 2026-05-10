using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu]
public class ResourceTile : Tile
{
    public ResourceType resourceType = ResourceType.Other;
    public float resourceEfficiency = 0;
}

public enum ResourceType
{
    Other,
    Sand,
    wood,
    fiber,
    Metal,
    Stone,
    Coal,
}