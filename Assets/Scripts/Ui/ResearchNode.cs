using UnityEngine;
using UnityEngine.EventSystems;

public class ResearchNode : MonoBehaviour, IPointerClickHandler
{
    public ResearchType research;
    private TechnologyManager technologyManager;
    private void Start()
    {
        technologyManager = GameObject.Find("Network Game Manager").GetComponent<TechnologyManager>();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        technologyManager.selectTechnologyControl(research);
    }

}
