using Unity.Netcode;
using UnityEngine;

public class TechnologyManager : NetworkBehaviour
{
    public NetworkList<Hash128> unlockedResearchId = new NetworkList<Hash128>();


    public override void OnNetworkSpawn()
    {
        unlockedResearchId.OnListChanged += onResearchChanged;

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
            return true;
        }

        //update resarch ui
    }
    






}
