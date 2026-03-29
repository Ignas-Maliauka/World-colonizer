using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu]
public class ResourceTile : Tile
{
    public string resourceName;
    public ResourceType resourceType;

}
public enum ResourceType
{
    Grass,
    Sand,
    Metal,
    Stone,
    Coal
}