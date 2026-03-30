using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridData : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;

    public Dictionary<Vector3Int, ResourceTileData> dataMap = new Dictionary<Vector3Int, ResourceTileData>();

    private void Start()
    {
        InitializeFromTilemap();
        recalculateAllTileEfficiency();

    }

    private void InitializeFromTilemap()
    {
        dataMap.Clear();

        BoundsInt bounds = tilemap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (!tilemap.HasTile(pos))
                continue;

            ResourceTile tile = tilemap.GetTile<ResourceTile>(pos);

            if (tile == null || tile.resourceType == ResourceType.Other)
                continue;

            ResourceTileData data = new ResourceTileData
            {
                type = tile.resourceType,
                efficiency = tile.resourceEfficiency,
                isOccupied = false
            };

            dataMap[pos] = data;
        }

    }
    private void recalculateAllTileEfficiency()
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
        dataMap = tempData;
    }
    private float calculateTileEfficiency(float baseEfficiency, int neighbours, Vector3 pos)
    {
        float eff = baseEfficiency * (Vector3.Distance(pos, Vector3.zero) * 0.3f + 10) * Mathf.Pow(1.2f, neighbours);
        return Mathf.Round(eff);
    }
}
public struct ResourceTileData
{
    public ResourceType type;
    public float efficiency;
    public bool isOccupied;
}