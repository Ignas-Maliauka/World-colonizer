using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GridPlacement : MonoBehaviour
{
    private GameManager gameManager;
    public Grid grid;
    public GameObject objectToPlace;
    void Start()
    {
        gameManager = GetComponent<GameManager>();
    }
    public bool tryBuild(Vector3 worldPos, PlayerInventory playerInventory)
    {
        if (gameManager.focusBuild == null)
        {
            return false;
        }

        List<Resource> resourceReduction = new List<Resource>();
        foreach (KeyValuePair<Resource, int> resourceBuildCost in gameManager.focusBuild.cost)
        {
            int playerResourceAmount;
            try
            {
                playerResourceAmount = playerInventory.resources.Find(x => x == resourceBuildCost.Key).amount;
            }
            catch
            {
                Debug.Log("Player does not have resource: " + resourceBuildCost.Key.resourceName);
                return false;
            }
            if (resourceBuildCost.Value > playerResourceAmount)
            {
                return false;
            }
            resourceReduction.Add(resourceBuildCost.Key);
            resourceReduction.Last().amount = resourceBuildCost.Value;
        }
        //playerInventory.removeResource(resourceReduction);
        placeObject(worldPos);
        return true;
    }
    public void placeObject(Vector3 worldPos)
    {
        if (objectToPlace != null)
        {
            Vector3Int gridPos = grid.WorldToCell(worldPos);
            objectToPlace.transform.position = grid.GetCellCenterLocal(gridPos);
        }
        else
        {
            Vector3Int gridPos = grid.WorldToCell(worldPos);
            objectToPlace = Instantiate(gameManager.focusBuild.prefab, grid.GetCellCenterLocal(gridPos), Quaternion.Euler(Vector3.zero));
        }

    }
    public void changedBuildFocus()
    {
        if (objectToPlace != null)
        {
            Destroy(objectToPlace);
        }
    }
}
