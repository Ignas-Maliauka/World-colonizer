using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NewResearch", menuName = "Research")]
public class ResearchType : ScriptableObject
{
    public Categories researchCategry;
    public string researchName;
    public string researchDescription;
    public List<ResearchType> researchPrerequisites;
    public List<CostEntry> costList;

    private Dictionary<Resource, int> Cost;
    public Dictionary<Resource, int> cost
    {
        get
        {
            if (Cost == null)
            {
                Cost = new Dictionary<Resource, int>();
                foreach (var entry in costList)
                {
                    Cost[entry.resource] = entry.amount;
                }
            }
            return Cost;
        }
    }
    public int researchTime;

}
