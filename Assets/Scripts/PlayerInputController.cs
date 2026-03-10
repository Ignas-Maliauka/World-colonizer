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
    void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        inputActionMap.Enable();
        moveAction = inputActionMap.FindAction("Move");
        touchAction = inputActionMap.FindAction("Touch");
        moveAction.Enable();
        touchAction.Enable();
        playerController = GetComponent<PlayerController>();
    }
    void Update()
    {
        playerController.moveInput = moveAction.ReadValue<Vector2>();
        TouchState pos = touchAction.ReadValue<TouchState>();
        if(pos.position != Vector2.zero)
            Debug.Log("Touch detected at position: " + pos);
    }
}
