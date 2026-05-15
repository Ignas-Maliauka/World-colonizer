using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResearchCard : MonoBehaviour
{
    public ResearchType researchType;

    public TextMeshProUGUI researchName;
    public TextMeshProUGUI researchDescription;
    public TextMeshProUGUI researchPrerequisites;
    public TextMeshProUGUI researchCost;

    public void uploadResearch()
    {
        researchName.text = researchType.researchName;
        researchDescription.text = researchType.researchDescription;
        researchPrerequisites.text = "Prerequisites: " + string.Join(", ", researchType.researchPrerequisites);
        string costString = "Cost: ";
        foreach (KeyValuePair<Resource, int> costEntry in researchType.cost)
        {
            costString += $"{costEntry.Value} {costEntry.Key}, ";
        }
        researchCost.text = costString.TrimEnd(',', ' ');
    }
}
