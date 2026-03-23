using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField]
    InputActionAsset inputActionMap;
    PlayerController playerController;
    GameObject gameManager;
    InputAction moveAction;
    InputAction touchAction;
    InputAction jumpAction;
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

            bool result = placementSystem.tryBuild(worldPos, inventory);
        }

    }

}
