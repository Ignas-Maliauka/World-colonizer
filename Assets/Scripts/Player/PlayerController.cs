using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using static UnityEngine.ParticleSystem;

public class PlayerController : NetworkBehaviour
{
    public NetworkVariable<PlayerState> currentState = new NetworkVariable<PlayerState>(PlayerState.Idle);
    public float moveSpeed;

    private UiManager uiManager;
    private PlayerInventory playerInventory;
    private Rigidbody2D playerRigidbody;
    public static GameObject LocalPlayer;
    [SerializeField] private AudioClip resourceGatherClip;
    [SerializeField] private ParticleSystem resourceGetParticle;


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
        resourceGetParticle = FindFirstObjectByType<ParticleSystem>();
    }





    public override void OnNetworkSpawn()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();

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
    }


    private void movePlayer(Vector2 moveInput)
    {
        playerRigidbody.linearVelocity = moveInput * moveSpeed;
    }
    public void moveInputSet(Vector2 input)
    {
        if (input != Vector2.zero)
        {
            currentState.Value = PlayerState.Moving;
            interactionCancel();
        }
        else if (currentState.Value == PlayerState.Moving)
        {
            currentState.Value = PlayerState.Idle;
        }
        movePlayer(input);

    }

    public void beginMining(RuntimeTileData tileData, Vector3Int cell)
    {
        float miningLevel = PlayerModifierManager.instance.getModifier(ModifierType.MiningLevel);
        if (miningLevel < tileData.miningLevel)
        {
            InformationPanel.instance.updateInformation($"Can't mine this tile. Required mining level: {tileData.miningLevel}");
            return;
        }
        currentState.Value = PlayerState.Interacting;
        float timeToMine = 1f / (PlayerModifierManager.instance.getModifier(ModifierType.MiningSpeed) * 0.02f * tileData.efficiency);
        uiManager.startProgressBar(timeToMine, () => onMiningProgressCallback(tileData, cell));
    }
    private void onMiningProgressCallback(RuntimeTileData tileData, Vector3Int cell)
    {
        AudioSource.PlayClipAtPoint(resourceGatherClip, cell);
        resourceGetParticle.transform.position = cell;
        resourceGetParticle.textureSheetAnimation.SetSprite(0, tileData.resource.sprite);
        resourceGetParticle.Play();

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