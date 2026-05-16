using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ResearchCard : MonoBehaviour, IPointerClickHandler
{
    public ResearchType researchType;
    private TechnologyManager technologyManager;

    public TextMeshProUGUI researchName;
    public TextMeshProUGUI researchDescription;
    public TextMeshProUGUI researchPrerequisites;
    public TextMeshProUGUI researchCost;
    private void Start()
    {
        technologyManager = GameObject.Find("Network Game Manager").GetComponent<TechnologyManager>();
    }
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
    public void OnPointerClick(PointerEventData eventData)
    {
        technologyManager.selectTechnologyControl(researchType);
    }
}
