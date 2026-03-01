using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    PlayerInput playerInput;
    PlayerController playerController;
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        playerController = GetComponent<PlayerController>();
    }
    void Update()
    {
        playerController.moveInput = playerInput.actions["Move"].ReadValue<Vector2>();
    }
}
