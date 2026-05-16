using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;

public class TechnologyManager : NetworkBehaviour
{

    public NetworkList<FixedString64Bytes> unlockedResearchId = new NetworkList<FixedString64Bytes>();

    private List<ResearchType> availableResearch = new List<ResearchType>();
    private List<ResearchType> allResearch = new List<ResearchType>();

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
    }
    public override void OnNetworkDespawn()
    {
        unlockedResearchId.OnListChanged -= onResearchChanged;
    }
    private void onResearchChanged(NetworkListEvent<FixedString64Bytes> evt)
    {
        Debug.Log($"Research changed from {evt.PreviousValue} to {evt.Value}");
        Debug.Log($"Current unlocked research: {unlockedResearchId.Count}");
    }


    public void unlockResearch()
    {
        if(currentResearch == null)
        {
            return;
        }
        else if (unlockedResearchId.Contains(currentResearch.Guid.ToString()))
        {
            return;
        }
        else
        {
            //check if prerequisites are met
            foreach (ResearchType prerequisite in currentResearch.researchPrerequisites)
            {
                if(prerequisite == null)
                {
                    continue;
                }
                if (!unlockedResearchId.Contains(prerequisite.Guid.ToString()))
                {
                    return;
                }
            }
            //check if player has enough resources
            //foreach ( KeyValuePair<Resource, int> cost in researchType.cost)
            //{
            //    if (!PlayerResourceManager.Instance.HasResource(costEntry.resource, costEntry.amount))
            //    {
            //        return false;
            //    }
            //}
            //deduct resources
            //foreach (var costEntry in researchType.costList)
            //{
            //    PlayerResourceManager.Instance.DeductResource(costEntry.resource, costEntry.amount);
            //}
            //unlock research
            unlockedResearchId.Add(currentResearch.Guid.ToString());
            recalculateAvailableResearch();
            updateTechnologiesUI();
            researchButton.GetComponentInChildren<TextMeshProUGUI>().text = "Research";
            return;
        }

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
            if(research.researchCategory != currentCategory)
            {
                continue;
            }
            bool requirementsMet = true;

            foreach (ResearchType requirement in research.researchPrerequisites)
            {
                if(requirement == null)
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
