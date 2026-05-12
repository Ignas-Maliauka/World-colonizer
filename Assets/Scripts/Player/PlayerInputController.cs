using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] GameObject gameManager;
    [SerializeField] Tilemap tilemap;
    [SerializeField] GridPlacement placementSystem;
    [SerializeField] PlayerInventory inventory;

    public PlayerInput playerInput;

    public Vector2 moveInput;

    private InputAction moveAction;
    private InputAction touchAction;
    private InputAction doubleTapAction;
    private InputAction touchPositionAction;

    private bool initialized = false;

    private void OnDisable()
    {
        if (touchAction != null)
            touchAction.performed -= touchPressed;

        if (doubleTapAction != null)
            doubleTapAction.performed -= doubleTapPressed;
    }
    private void touchPressed(InputAction.CallbackContext context)
    {
        resolveTouch();
    }
    private void doubleTapPressed(InputAction.CallbackContext context)
    {
        resolveDoubleTap();
    }

    IEnumerator initialisation()
    {
        yield return new WaitUntil(() => FindFirstObjectByType<GameManager>() != null);

        gameManager = GameObject.Find("Game Manager");
        placementSystem = gameManager.GetComponent<GridPlacement>();

        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions.FindAction("Move");
        touchAction = playerInput.actions.FindAction("Touch");
        doubleTapAction = playerInput.actions.FindAction("Double Tap");
        touchPositionAction = playerInput.actions.FindAction("Touch Position");

        touchAction.performed += touchPressed;
        doubleTapAction.performed += doubleTapPressed;

        playerController = GetComponent<PlayerController>();
        inventory = GetComponent<PlayerInventory>();
        tilemap = GameObject.Find("Ground").GetComponent<Tilemap>();
        initialized = true;
    }
    private void Start()
    {
        StartCoroutine(initialisation());
    }
    private void resolveTouch()
    {

        Vector2 touchPos = touchPositionAction.ReadValue<Vector2>();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(
                new Vector3(touchPos.x, touchPos.y, -1)
        );
        Vector3Int cell = tilemap.WorldToCell(worldPos);
        ResourceTileData tileData;
        bool found = findClickedObject(cell, out tileData);

        if (found)
        {
            InformationPanel.instance.updateInformation($"Resource type: {tileData.resource.name}\nEfficiency: {tileData.efficiency} units");
        }
        bool result = placementSystem.tryBuild(worldPos, inventory);
    }
    private void resolveDoubleTap()
    {
        Vector2 touchPos = touchPositionAction.ReadValue<Vector2>();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(
                new Vector3(touchPos.x, touchPos.y, -1)
        );
        Vector3Int cell = tilemap.WorldToCell(worldPos);
        ResourceTileData tileData;
        bool found = findClickedObject(cell, out tileData);
        if (found)
        {
            InformationPanel.instance.updateInformation($"Resource type: {tileData.resource.name}\nEfficiency: {tileData.efficiency} units");
            playerController.beginMining(tileData);
        }
    }
    void Update()
    {
        if (initialized == false)
        {
            return;
        }
        moveInput = moveAction.ReadValue<Vector2>();
        
    }

    private bool findClickedObject(Vector3Int cell, out ResourceTileData tileData)
    {
        bool found = false;
        found = gameManager.GetComponent<GridData>().objectDataMap.TryGetValue(cell, out tileData);
        if (found == true)
        {
            return true;
        }

        found = gameManager.GetComponent<GridData>().groundDataMap.TryGetValue(cell, out tileData);
        return found;
    }
}
