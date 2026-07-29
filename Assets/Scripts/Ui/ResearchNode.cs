using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ResearchNode : MonoBehaviour, IPointerClickHandler
{
    public ResearchType research;
    private TechnologyManager technologyManager;
    public bool researched = false;
    public Image highlightImage;
    private void Start()
    {
        technologyManager = GameObject.Find("Network Game Manager").GetComponent<TechnologyManager>();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!researched)
        {
            technologyManager.selectTechnologyControl(this);
        }
    }
    public void setHighlight(bool state)
    {
        highlightImage.enabled = state;
    }
    public void setResearchedState()
    {
        researched = true;
        transform.GetComponent<Image>().color = Color.yellow;
    }
}
