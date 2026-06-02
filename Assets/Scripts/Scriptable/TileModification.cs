using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu]
public class TileModification : Tile
{
    public Resource resource = null;
    public float resourceEfficiency = 0;
    public int miningLevel = 1;
    public GameObject buildingObject = null;
}
