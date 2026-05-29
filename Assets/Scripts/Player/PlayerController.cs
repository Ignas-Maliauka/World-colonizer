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

    public static GameObject LocalPlayer;


    public override void OnDestroy()
    {
        if (LocalPlayer == gameObject)
        {
            LocalPlayer = null;
        }
    }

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
        if (IsOwner)
        {
            LocalPlayer = this.gameObject;
        }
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
            interactionCancel();
            movePlayer(input);
        }
        else if (currentState.Value == PlayerState.Moving)
        {
            currentState.Value = PlayerState.Idle;
        }

    }

    public void beginMining(ResourceTileData tileData)
    {
        float miningLevel = PlayerModifierManager.instance.getModifier(ModifierType.MiningLevel);
        if (miningLevel < tileData.miningLevel)
        {
            InformationPanel.instance.updateInformation($"Can't mine this tile. Required mining level: {tileData.miningLevel}");
            return;
        }
        currentState.Value = PlayerState.Interacting;
        float timeToMine = 1f / (PlayerModifierManager.instance.getModifier(ModifierType.MiningSpeed) * 0.02f * tileData.efficiency);
        uiManager.startProgressBar(timeToMine, () => onMiningProgressCallback(tileData));
    }
    private void onMiningProgressCallback(ResourceTileData tileData)
    {
        playerInventory.addResource(tileData.resource, 1);
    }

    private void interactionCancel()
    {
        uiManager.cancelProgressBar();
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