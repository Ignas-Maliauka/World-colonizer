using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class TechnologyManager : NetworkBehaviour
{

    public NetworkList<FixedString64Bytes> unlockedResearchId = new NetworkList<FixedString64Bytes>();

    private List<ResearchType> allResearch = new List<ResearchType>();
    private NetworkObject localPlayerObject = null;
    [Header("Related technology scripts")]
    public BuildingUnlockManager buildingUnlockManager;
    public PlayerModifierManager playerModifierManager;
    public CreateTechnologyTree createTechnologyTree;

    [Header("UI References")]
    [SerializeField]
    private GameObject technologyDetailsPanel;
    [SerializeField]
    private TextMeshProUGUI researchNameText;
    [SerializeField]
    private TextMeshProUGUI researchDescriptionText;
    [SerializeField]
    private Image researchIconImage;
    [SerializeField]
    private TextMeshProUGUI researchCostText;
    [SerializeField]
    private GameObject researchButton;


    private ResearchType currentResearch = null;
    private ResearchNode previousNodeCache;
    private void Start()
    {
        allResearch = new List<ResearchType>(Resources.LoadAll<ResearchType>("Research"));
        createTechnologyTree.GenerateLayout(allResearch);

    }
    public override void OnNetworkSpawn()
    {
        unlockedResearchId.OnListChanged += onResearchChanged;
    }
    public override void OnNetworkDespawn()
    {
        unlockedResearchId.OnListChanged -= onResearchChanged;
    }
    private void onResearchChanged(NetworkListEvent<FixedString64Bytes> evt)
    {
        unlockingResearch(evt.Value);

        Debug.Log($"Research changed from {evt.PreviousValue} to {evt.Value}");
        Debug.Log($"Current unlocked research: {unlockedResearchId.Count}");
    }
    //starts upon button click
    public void unlockResearch()
    {
        if (currentResearch == null)
        {
            return;
        }
        else if (unlockedResearchId.Contains(currentResearch.Guid.ToString()))
        {
            return;
        }

        //check if prerequisites are met
        foreach (ResearchType prerequisite in currentResearch.researchPrerequisites)
        {
            if (prerequisite == null)
            {
                continue;
            }
            if (!unlockedResearchId.Contains(prerequisite.Guid.ToString()))
            {
                return;
            }
        }
        //check if player has enough resources
        if (localPlayerObject == null)
        {
            try
            {
                localPlayerObject = NetworkManager.Singleton.SpawnManager.GetLocalPlayerObject();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error getting local player object: {e}");
                return;
            }
        }
        if (!localPlayerObject.GetComponent<PlayerInventory>().hasResources(currentResearch.cost))
        {
            InformationPanel.instance.updateInformation("Not enough resources to unlock research.");
            return;
        }
        //deduct resources
        if (!localPlayerObject.GetComponent<PlayerInventory>().removeResource(currentResearch.cost))
        {
            Debug.Log("Failed to deduct resources.");
            return;
        }

        //unlock research
        unlockedResearchId.Add(currentResearch.Guid.ToString());
        previousNodeCache.setResearchedState();
        deselectedTechnology();

    }
    private void unlockingResearch(FixedString64Bytes researchId)
    {
        ResearchType newResearch = allResearch.Find(r => r.Guid.ToString() == researchId);
        if (newResearch.buildItem != null)
        {
            buildingUnlockManager.unlockBuildItem(newResearch.buildItem);
        }
        if (newResearch.modifierType != ModifierType.None)
        {
            playerModifierManager.addModifier(newResearch.modifierType, newResearch.modifierValue);
        }
    }

    public void selectTechnologyControl(ResearchNode node)
    {
        if (previousNodeCache == node)
        {
            deselectedTechnology();
            return;
        }
        if (previousNodeCache != null)
        {
            previousNodeCache.setHighlight(false);
        }
        node.setHighlight(true);
        previousNodeCache = node;
        currentResearch = node.research;
        //researchButton.SetActive(true);
        updateTechnologyDetailsPanel(node.research);
    }
    private void updateTechnologyDetailsPanel(ResearchType research)
    {
        technologyDetailsPanel.SetActive(true);
        researchNameText.text = research.researchName;
        researchDescriptionText.text = research.researchDescription;
        researchIconImage.sprite = research.image;
        researchCostText.text = "Cost: " + string.Join(", ", research.costList.ConvertAll(c => c.resource.resourceName + ": " + c.amount));
        researchButton.GetComponentInChildren<TextMeshProUGUI>().text = currentResearch.researchName;
    }

    public void deselectedTechnology()
    {
        technologyDetailsPanel.SetActive(false);
        researchButton.GetComponentInChildren<TextMeshProUGUI>().text = "Select Research";
        currentResearch = null;
        if (previousNodeCache != null)
        {
            previousNodeCache.setHighlight(false);
            previousNodeCache = null;
        }
    }
}
