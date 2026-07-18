using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class TechnologyManager : NetworkBehaviour
{

    public NetworkList<FixedString64Bytes> unlockedResearchId = new NetworkList<FixedString64Bytes>();

    private List<ResearchType> availableResearch = new List<ResearchType>();
    private List<ResearchType> allResearch = new List<ResearchType>();
    private NetworkObject localPlayerObject = null;
    [Header("Related technology scripts")]
    public BuildingUnlockManager buildingUnlockManager;
    public PlayerModifierManager playerModifierManager;
    public CreateTechnologyTree createTechnologyTree;

    [Header("UI References")]
    public GameObject technologyUiParent;
    public GameObject researchButton;

    private Categories currentCategory = Categories.None;
    private ResearchType currentResearch = null;
    public override void OnNetworkSpawn()
    {
        unlockedResearchId.OnListChanged += onResearchChanged;
    }
    private void Start()
    {
        allResearch = new List<ResearchType>(Resources.LoadAll<ResearchType>("Research"));
        recalculateAvailableResearch();
        createTechnologyTree.GenerateLayout(allResearch);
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



        currentResearch = null;
        researchButton.GetComponentInChildren<TextMeshProUGUI>().text = "Research";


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
        recalculateAvailableResearch();
        updateTechnologiesUI();
    }
    //check if research is unlocked or is unlocked soon
    private void recalculateAvailableResearch()
    {
        availableResearch.Clear();
        foreach (ResearchType research in allResearch)
        {
            if (unlockedResearchId.Contains(research.Guid.ToString()))
            {
                continue;
            }
            if (research.researchCategory != currentCategory)
            {
                continue;
            }
            bool requirementsMet = true;

            foreach (ResearchType requirement in research.researchPrerequisites)
            {
                if (requirement == null)
                {
                    break;
                }
                if (!unlockedResearchId.Contains(requirement.Guid.ToString()))
                {
                    requirementsMet = false;
                    break;
                }
            }

            if (requirementsMet)
            {
                availableResearch.Add(research);
            }
        }
        updateTechnologiesUI();
    }
    public void updateTechnologiesUI()
    {
        int i = 0;
        foreach (ResearchType research in availableResearch)
        {
            GameObject technologyCard = technologyUiParent.transform.GetChild(i).gameObject;
            technologyCard.SetActive(true);
            ResearchCard technologyScript = technologyCard.GetComponent<ResearchCard>();
            technologyScript.researchType = research;
            technologyScript.uploadResearch();
            i++;
        }
        //bad short term implementation
        for (int j = i; j < 20; j++)
        {
            technologyUiParent.transform.GetChild(j).gameObject.SetActive(false);
        }
    }
    public void controlTechnologyCategoryPanels(string category)
    {
        try
        {
            Categories cat = (Categories)System.Enum.Parse(typeof(Categories), category);
            currentCategory = cat;
            recalculateAvailableResearch();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error parsing category: {category}. Exception: {e}");
        }

    }
    public void selectTechnologyControl(ResearchType researchType)
    {
        currentResearch = researchType;
        researchButton.SetActive(true);
        researchButton.GetComponentInChildren<TextMeshProUGUI>().text = researchType.researchName;
    }
    public void deselectedTechnology()
    {
        researchButton.GetComponentInChildren<TextMeshProUGUI>().text = "Research";
        currentResearch = null;
    }
}
