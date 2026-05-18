using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu]
public class ResourceTile : Tile
{
    public Resource resource = null;
    public float resourceEfficiency = 0;
    public int miningLevel = 1;
}
