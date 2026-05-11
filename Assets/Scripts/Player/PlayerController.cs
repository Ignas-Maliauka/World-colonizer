using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.CullingGroup;

public class PlayerController : NetworkBehaviour
{
    public NetworkVariable<PlayerState> currentState = new NetworkVariable<PlayerState>(PlayerState.Idle);
    public Vector2 moveInput;
    public override void OnNetworkSpawn()
    {
        currentState.OnValueChanged += OnStateChanged;
    }

    public override void OnNetworkDespawn()
    {
        currentState.OnValueChanged -= OnStateChanged;
    }
    private void OnStateChanged(PlayerState previous, PlayerState current)
    {
        // Handle state change logic here
        Debug.Log($"Player state changed from {previous} to {current}");
    }

    void Update()
    {
        movePlayer(moveInput);
    }
    public void movePlayer(Vector2 moveInput)
    {
        transform.Translate(moveInput * Time.deltaTime * 5f);
    }
    public void moveInputSet(Vector2 input)
    {
        moveInput = input;
    }

    public void beginMining(ResourceTileData tileData)
    {
        currentState.Value = PlayerState.Interacting;
        // Implement mining logic here
    }



}
public enum PlayerState
{
    Idle,
    Moving,
    Interacting,
    Building,
    Researching    
}