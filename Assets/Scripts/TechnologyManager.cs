using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class TechnologyManager : NetworkBehaviour
{
    public NetworkList<Hash128> unlockedResearchId = new NetworkList<Hash128>();
    private List<ResearchType> availableResearch = new List<ResearchType>();
    public GameObject technologyUiParent;
    private List<ResearchType> allResearch = new List<ResearchType>();
    public override void OnNetworkSpawn()
    {
        unlockedResearchId.OnListChanged += onResearchChanged;

    }
    private void Start()
    {
        allResearch = new List<ResearchType>(Resources.LoadAll<ResearchType>("Research"));
        recalculateAvailableResearch();
        updateTechnologiesUI();
    }
    public override void OnNetworkDespawn()
    {
        unlockedResearchId.OnListChanged -= onResearchChanged;
    }
    private void onResearchChanged(NetworkListEvent<Hash128> evt)
    {
        Debug.Log($"Research changed from {evt.PreviousValue} to {evt.Value}");
    }


    public bool unlockResearch(ResearchType researchType)
    {
        if (unlockedResearchId.Contains(researchType.Guid))
        {
            return false;
        }
        else
        {
            //check if prerequisites are met
            foreach (ResearchType prerequisite in researchType.researchPrerequisites)
            {
                if (!unlockedResearchId.Contains(prerequisite.Guid))
                {
                    return false;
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
            unlockedResearchId.Add(researchType.Guid);
            recalculateAvailableResearch();
            updateTechnologiesUI();
            return true;
        }

        //update resarch ui
    }
    //check if research is unlocked or is unlocked soon
    private void recalculateAvailableResearch()
    {
        availableResearch.Clear();
        foreach (ResearchType research in allResearch)
        {
            if (unlockedResearchId.Contains(research.Guid))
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
                if (!unlockedResearchId.Contains(requirement.Guid))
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





}
