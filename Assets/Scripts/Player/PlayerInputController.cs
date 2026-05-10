using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering.Universal;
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

    private InputAction moveAction;
    private InputAction touchAction;
    private InputAction doubleTapAction;
    private InputAction touchPositionAction;

    private bool initialized = false;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        touchAction.performed -= touchPressed;
        doubleTapAction.performed -= doubleTapPressed;
    }
    private void touchPressed(InputAction.CallbackContext context)
    {
        resolveTouch();
        Debug.Log("Touch Pressed");
    }
    private void doubleTapPressed(InputAction.CallbackContext context)
    {
        Debug.Log("Double Tapped");
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        initialisation();
    }
    private void initialisation()
    {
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
            InformationPanel.instance.updateInformation($"Resource type: {tileData.type}\nEfficiency: {tileData.efficiency} units");
        }
        bool result = placementSystem.tryBuild(worldPos, inventory);
    }

    void Update()
    {
        if (initialized == false)
        {
            return;
        }
        playerController.moveInput = moveAction.ReadValue<Vector2>();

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
