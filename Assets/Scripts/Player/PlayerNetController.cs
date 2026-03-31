using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

public class PlayerNetController : NetworkBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private PlayerClientController playerClientController;
    [SerializeField] private PlayerInputController playerInputController;
    

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            playerInput.enabled = false;
            playerClientController.enabled = false;
            playerInputController.enabled = false;
        }
        if (!IsServer)
        {
            playerController.enabled = false;

        }
    }
    [Rpc(target: SendTo.Server)]
    private void UpdateInputServerRpc(Vector2 moveInput)
    {
        playerController.moveInputSet(moveInput);
    }
    private void LateUpdate()
    {
        if (!IsOwner)
        {
            return;
        }
        UpdateInputServerRpc(playerController.moveInput);

    }
}
