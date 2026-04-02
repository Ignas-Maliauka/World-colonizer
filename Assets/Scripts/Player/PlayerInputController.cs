using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Tilemaps;

public class PlayerInputController : MonoBehaviour
{

    [SerializeField] InputActionAsset inputActionMap;
    [SerializeField] PlayerController playerController;
    [SerializeField] GameObject gameManager;
    [SerializeField] InputAction moveAction;
    [SerializeField] InputAction touchAction;
    [SerializeField] InputAction jumpAction;
    [SerializeField] Tilemap tilemap;
    [SerializeField] GridPlacement placementSystem;
    [SerializeField] PlayerInventory inventory;
    private bool initialized = false;
    void Start()
    {
        StartCoroutine(initialisation());
    }
    IEnumerator initialisation()
    {
        yield return null; yield return null; yield return null;
        gameManager = GameObject.Find("Game Manager");
        placementSystem = gameManager.GetComponent<GridPlacement>();
        moveAction = inputActionMap.FindAction("Move");
        touchAction = inputActionMap.FindAction("Touch");
        jumpAction = inputActionMap.FindAction("jump");
        playerController = GetComponent<PlayerController>();
        inventory = GetComponent<PlayerInventory>();
        tilemap = GameObject.Find("Ground").GetComponent<Tilemap>();
        initialized = true;
    }
    void Update()
    {
        if(initialized == false)
        {
            return;
        }
        gameManager = GameObject.Find("Game Manager");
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
