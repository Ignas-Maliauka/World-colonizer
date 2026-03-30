using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Tilemaps;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField]
    InputActionAsset inputActionMap;
    PlayerController playerController;
    GameObject gameManager;
    InputAction moveAction;
    InputAction touchAction;
    InputAction jumpAction;
    Tilemap tilemap;
    GridPlacement placementSystem;
    PlayerInventory inventory;
    void Start()
    {
        gameManager = GameObject.Find("Game Manager");
        placementSystem = gameManager.GetComponent<GridPlacement>();
        moveAction = inputActionMap.FindAction("Move");
        touchAction = inputActionMap.FindAction("Touch");
        jumpAction = inputActionMap.FindAction("jump");
        playerController = GetComponent<PlayerController>();
        inventory = GetComponent<PlayerInventory>();
        tilemap = GameObject.Find("Ground").GetComponent<Tilemap>();
    }
    void Update()
    {

        playerController.moveInput = moveAction.ReadValue<Vector2>();
        TouchState touch = touchAction.ReadValue<TouchState>();

        if (jumpAction.triggered)
        {
            Debug.Log("Jump triggered");
        }


        if (EventSystem.current.IsPointerOverGameObject())
        {

            return;
        }
        if (touch.isPrimaryTouch)
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(
                new Vector3(touch.position.x, touch.position.y, -1)
            );
            Vector3Int cell = tilemap.WorldToCell(worldPos);
            ResourceTileData tileData;

            bool found = gameManager.GetComponent<GridData>().dataMap.TryGetValue(cell, out tileData);

            if (found)
            {
                InformationPanel.instance.updateInformation($"Resource type: {tileData.type}\nEfficiency: {tileData.efficiency} units");
            }
            bool result = placementSystem.tryBuild(worldPos, inventory);
        }

    }

}
