using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField]
    InputActionAsset inputActionMap;
    PlayerController playerController;
    GameManager gameManager;
    InputAction moveAction;
    InputAction touchAction;
    InputAction jumpAction;
    void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        moveAction = inputActionMap.FindAction("Move");
        touchAction = inputActionMap.FindAction("Touch");
        jumpAction = inputActionMap.FindAction("jump");
        playerController = GetComponent<PlayerController>();
    }
    void Update()
    {

        playerController.moveInput = moveAction.ReadValue<Vector2>();
        TouchState pos = touchAction.ReadValue<TouchState>();
        if(jumpAction.triggered)
        {
            Debug.Log("Jump triggered");
        }
    }
}
