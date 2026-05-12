using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerController : NetworkBehaviour
{
    public NetworkVariable<PlayerState> currentState = new NetworkVariable<PlayerState>(PlayerState.Idle);

    private UiManager uiManager;
    private PlayerInventory playerInventory;

    private IEnumerator initialisation()
    {
        yield return new WaitUntil(() => FindFirstObjectByType<UiManager>() != null);

        uiManager = FindFirstObjectByType<UiManager>();
        playerInventory = GetComponent<PlayerInventory>();
    }





    public override void OnNetworkSpawn()
    {
        currentState.OnValueChanged += OnStateChanged;
        StartCoroutine(initialisation());
        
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


    private void movePlayer(Vector2 moveInput)
    {
        transform.Translate(moveInput * Time.deltaTime * 5f);
    }
    public void moveInputSet(Vector2 input)
    {
        if (input != Vector2.zero)
        {
            currentState.Value = PlayerState.Moving;
        }else if(currentState.Value == PlayerState.Moving)
        {
            currentState.Value = PlayerState.Idle;
        }
        movePlayer(input);
    }

    public void beginMining(ResourceTileData tileData)
    {
        currentState.Value = PlayerState.Interacting;
        uiManager.startProgressBar(1, () => onMiningDoneCallback(tileData));
    }

    private void onMiningDoneCallback(ResourceTileData tileData)
    {
        currentState.Value = PlayerState.Idle;
        playerInventory.addResource(tileData.resource, 1);
        Debug.Log("Mining done!");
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