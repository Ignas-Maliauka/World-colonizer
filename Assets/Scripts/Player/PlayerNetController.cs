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
    // Writting an eplenation because i keep forgeting on how this works
    // The host object has everything enabled, clients dont have playerController enabled.
    // The clients send their input to the server using UpdateInputServerRpc
    // server updates the playerController's moveInput with the received input.
    // Network transform syncs the position of the player object across the network,
    // all clients see the updated position based on the server's playerController. since authority mode is server.
    private void LateUpdate()
    {
        if (!IsOwner)
        {
            return;
        }
        UpdateInputServerRpc(playerInputController.moveInput);

    }

}
