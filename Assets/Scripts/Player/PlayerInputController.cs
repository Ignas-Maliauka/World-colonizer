using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] GameObject gameManager;
    [SerializeField] Tilemap tilemap;
    [SerializeField] GridPlacement placementSystem;
    [SerializeField] private Animator animator;

    public PlayerInput playerInput;

    public Vector2 moveInput;

    private InputAction moveAction;
    private InputAction touchAction;
    private InputAction doubleTapAction;
    private InputAction touchPositionAction;

    private bool initialized = false;
    [SerializeField] private bool mouseOverUI;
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

        if (IsPointerOverUI(touchPos))
        {
            return;
        }

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(
                new Vector3(touchPos.x, touchPos.y, -1)
        );
        Vector3Int cell = tilemap.WorldToCell(worldPos);
        RuntimeTileData tileData;
        bool found = findClickedObject(cell, out tileData);
        if (found)
        {
            if (tileData.resource != null)
            {
                InformationPanel.instance.updateInformation($"Resource type: {tileData.resource.name}\nEfficiency: {tileData.efficiency} units");
            }
            else if (tileData.buildingObject != null)
            {
                gameManager.GetComponent<UiManager>().openResearch();
            }
        }
        bool result = placementSystem.tryBuild(worldPos);
    }
    private void resolveDoubleTap()
    {
        Vector2 touchPos = touchPositionAction.ReadValue<Vector2>();
        if (IsPointerOverUI(touchPos))
        {
            return;
        }
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(
                new Vector3(touchPos.x, touchPos.y, -1)
        );
        Vector3Int cell = tilemap.WorldToCell(worldPos);
        RuntimeTileData tileData;
        bool found = findClickedObject(cell, out tileData);
        if (found)
        {
            if (tileData.resource != null)
            {
                InformationPanel.instance.updateInformation($"Resource type: {tileData.resource.name}\nEfficiency: {tileData.efficiency} units");
                playerController.beginMining(tileData, cell);
            }
        }
    }
    private bool IsPointerOverUI(Vector2 screenPos)
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = screenPos;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        return results.Count > 0;
    }
    void Update()
    {
        if (!initialized)
            return;

        moveInput = moveAction.ReadValue<Vector2>();



        UpdateAnimation(moveInput);

        Vector2 touchPos = touchPositionAction.ReadValue<Vector2>();
        mouseOverUI = IsPointerOverUI(touchPos);
    }
    private void UpdateAnimation(Vector2 moveInput)
    {
        animator.SetFloat("MoveX", moveInput.x);
        animator.SetFloat("MoveY", moveInput.y);
        if (moveInput == Vector2.zero)
        {
            animator.SetBool("Moving", false);
        }
        else
        {
            animator.SetBool("Moving", true);
        }
    }
    private bool findClickedObject(Vector3Int cell, out RuntimeTileData tileData)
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
