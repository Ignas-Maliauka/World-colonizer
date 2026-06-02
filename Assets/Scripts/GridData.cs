using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridData : MonoBehaviour
{
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Tilemap objectTilemap;


    public Dictionary<Vector3Int, RuntimeTileData> groundDataMap = new Dictionary<Vector3Int, RuntimeTileData>();
    public Dictionary<Vector3Int, RuntimeTileData> objectDataMap = new Dictionary<Vector3Int, RuntimeTileData>();


    private void Start()
    {
        groundDataMap = InitializeFromTilemap(groundTilemap);
        objectDataMap = InitializeFromTilemap(objectTilemap);
        groundDataMap = recalculateAllTileEfficiency(groundDataMap);
        objectDataMap = recalculateAllTileEfficiency(objectDataMap);


    }

    private Dictionary<Vector3Int, RuntimeTileData> InitializeFromTilemap(Tilemap tilemap)
    {
        Dictionary<Vector3Int, RuntimeTileData> dataMap = new Dictionary<Vector3Int, RuntimeTileData>(); ;

        BoundsInt bounds = tilemap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (!tilemap.HasTile(pos))
                continue;

            TileModification tile = tilemap.GetTile<TileModification>(pos);

            if (tile == null || tile.resource == null)
                continue;

            RuntimeTileData data = new RuntimeTileData
            {
                resource = tile.resource,
                efficiency = tile.resourceEfficiency,
                miningLevel = tile.miningLevel,
                buildingObject = null
            };

            dataMap[pos] = data;
        }
        return dataMap;
    }
    private Dictionary<Vector3Int, RuntimeTileData> recalculateAllTileEfficiency(Dictionary<Vector3Int, RuntimeTileData> dataMap)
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
        Dictionary<Vector3Int, RuntimeTileData> tempData = new Dictionary<Vector3Int, RuntimeTileData>();
        foreach (var entry in dataMap)
        {
            Vector3Int pos = entry.Key;
            RuntimeTileData data = entry.Value;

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

        GameObject spawnedBuilding = Instantiate(building, worldPos, Quaternion.identity);

        RuntimeTileData data = new RuntimeTileData
        {
            buildingObject = spawnedBuilding
        };
        objectDataMap[position] = data;
    }
    public bool checkIfAvailable(Vector3Int position)
    {
        return !objectDataMap.ContainsKey(position);
    }
}
public class RuntimeTileData
{
    public Resource resource = null;
    public float efficiency = 0;
    public int miningLevel = 0;
    public GameObject buildingObject = null;
}