using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridData : MonoBehaviour
{
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Tilemap objectTilemap;


    public Dictionary<Vector3Int, ResourceTileData> groundDataMap = new Dictionary<Vector3Int, ResourceTileData>();
    public Dictionary<Vector3Int, ResourceTileData> objectDataMap = new Dictionary<Vector3Int, ResourceTileData>();


    private void Start()
    {
        groundDataMap = InitializeFromTilemap(groundTilemap);
        objectDataMap = InitializeFromTilemap(objectTilemap);
        groundDataMap = recalculateAllTileEfficiency(groundDataMap);
        objectDataMap = recalculateAllTileEfficiency(objectDataMap);


    }

    private Dictionary<Vector3Int, ResourceTileData> InitializeFromTilemap(Tilemap tilemap)
    {
        Dictionary<Vector3Int, ResourceTileData> dataMap = new Dictionary<Vector3Int, ResourceTileData>(); ;

        BoundsInt bounds = tilemap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (!tilemap.HasTile(pos))
                continue;

            ResourceTile tile = tilemap.GetTile<ResourceTile>(pos);

            if (tile == null || tile.resource == null)
                continue;

            ResourceTileData data = new ResourceTileData
            {
                resource = tile.resource,
                efficiency = tile.resourceEfficiency,
                miningLevel = tile.miningLevel
            };

            dataMap[pos] = data;
        }
        return dataMap;
    }
    private Dictionary<Vector3Int, ResourceTileData> recalculateAllTileEfficiency(Dictionary<Vector3Int, ResourceTileData> dataMap)
    {

        Vector3Int[] directions = new Vector3Int[]
        {
                Vector3Int.up,
                Vector3Int.down,
                Vector3Int.left,
                Vector3Int.right,
                new Vector3Int(1, 1, 0),
                new Vector3Int(-1, 1, 0),
                new Vector3Int(1, -1, 0),
                new Vector3Int(-1, -1, 0)
        };
        Dictionary<Vector3Int, ResourceTileData> tempData = new Dictionary<Vector3Int, ResourceTileData>();
        foreach (var entry in dataMap)
        {
            Vector3Int pos = entry.Key;
            ResourceTileData data = entry.Value;

            int neighborCount = 0;

            foreach (var dir in directions)
            {
                Vector3Int neighborPos = pos + dir;

                if (dataMap.ContainsKey(neighborPos))
                {
                    neighborCount++;
                }
            }
            data.efficiency = calculateTileEfficiency(data.efficiency, neighborCount, pos);
            tempData[pos] = data;
        }
        return tempData;
    }
    private float calculateTileEfficiency(float baseEfficiency, int neighbours, Vector3 pos)
    {
        float eff = baseEfficiency * (Vector3.Distance(pos, Vector3.zero) * 0.3f + 10) * Mathf.Pow(1.2f, neighbours);
        return Mathf.Round(eff);
    }


    public void addBuilding(Vector3Int position, GameObject building)
    {
        if (objectDataMap.ContainsKey(position))
        {
            return;
        }
        Vector3 worldPos = objectTilemap.GetCellCenterLocal(position);



        // Spawn building
        ResourceTile buildingTile = new ResourceTile();
        buildingTile.sprite = building.GetComponent<SpriteRenderer>().sprite;
        objectTilemap.SetTile(position, buildingTile);

        ResourceTileData data = new ResourceTileData
        {
            buildingObject = building
        };
        objectDataMap[position] = data;

    }
    public bool checkIfAvailable(Vector3Int position)
    {
        return !objectDataMap.ContainsKey(position);
    }
}
public class ResourceTileData
{
    public Resource resource = null;
    public float efficiency = 0;
    public int miningLevel = 0;
    public GameObject buildingObject = null;
}