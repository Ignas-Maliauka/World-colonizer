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
    public void placeObject(Vector3 worldPos)
    {
        if (gameManager.focusBuild != null && objectToPlace != null)
        {
            Vector3Int gridPos = grid.WorldToCell(worldPos);
            objectToPlace.transform.position = grid.GetCellCenterLocal(gridPos);
        }
        else if (gameManager.focusBuild != null)
        {
            Vector3Int gridPos = grid.WorldToCell(worldPos);
            objectToPlace = Instantiate(gameManager.focusBuild.prefab, grid.GetCellCenterLocal(gridPos), Quaternion.Euler(Vector3.zero));
        }
        else
        {
            return;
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
