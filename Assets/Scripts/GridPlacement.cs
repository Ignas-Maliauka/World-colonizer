using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GridPlacement : MonoBehaviour
{
    private GameManager gameManager;
    public Grid grid;
    public GameObject objectToPlace;
    private GridData gridData;

    public GameObject confirmationButton;
    void Start()
    {
        gridData = GetComponent<GridData>();
        gameManager = GetComponent<GameManager>();
    }
    public bool tryBuild(Vector3 worldPos)
    {
        if (gameManager.focusBuild == null)
        {
            return false;
        }
        if(gridData.checkIfAvailable(grid.WorldToCell(worldPos)) == false)
        {
            return false;
        }


        placeGhostObject(worldPos);
        return true;
    }
    public void placeGhostObject(Vector3 worldPos)
    {
        if (objectToPlace != null)
        {
            Vector3Int gridPos = grid.WorldToCell(worldPos);
            objectToPlace.transform.position = grid.GetCellCenterLocal(gridPos);
            gameManager.ghostBuildingPosition = gridPos;
        }
        else
        {
            Vector3Int gridPos = grid.WorldToCell(worldPos);
            objectToPlace = Instantiate(gameManager.focusBuild.prefab, grid.GetCellCenterLocal(gridPos), Quaternion.Euler(Vector3.zero));
            gameManager.ghostBuildingPosition = gridPos;
            confirmationButton.SetActive(true);
        }

    }
    public void confirmPlacement()
    {
        if (objectToPlace != null && gameManager.ghostBuildingPosition != Vector3Int.zero) {
            PlayerInventory playerInventory = PlayerController.LocalPlayer.GetComponent<PlayerInventory>();

            Dictionary<Resource, int> resourceReduction = new Dictionary<Resource, int>();
            foreach (KeyValuePair<Resource, int> resourceBuildCost in gameManager.focusBuild.cost)
            {
                int playerResourceAmount;
                try
                {
                    playerResourceAmount = playerInventory.resources.Find(x => x == resourceBuildCost.Key).amount;
                }
                catch
                {
                    InformationPanel.instance.updateInformation($"Not enough {resourceBuildCost.Key.name}\n Need {resourceBuildCost.Value}");
                    return;
                }
                if (resourceBuildCost.Value > playerResourceAmount)
                {
                    InformationPanel.instance.updateInformation($"Not enough {resourceBuildCost.Key.name}\n Need {resourceBuildCost.Value}");
                    return;
                }
                resourceReduction.Add(resourceBuildCost.Key, resourceBuildCost.Value);
            }
            playerInventory.removeResource(resourceReduction);
            Destroy(objectToPlace);

            gridData.addBuilding(gameManager.ghostBuildingPosition, objectToPlace);
        }
    }
    public void changedBuildFocus()
    {
        if (objectToPlace != null)
        {
            Destroy(objectToPlace);
        }
        confirmationButton.SetActive(false);
    }
}
