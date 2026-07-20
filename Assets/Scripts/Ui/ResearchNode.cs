using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ResearchNode : MonoBehaviour, IPointerClickHandler
{
    public ResearchType research;
    private TechnologyManager technologyManager;
    private bool highlighted = false;
    public Image highlightImage;
    private void Start()
    {
        technologyManager = GameObject.Find("Network Game Manager").GetComponent<TechnologyManager>();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        technologyManager.selectTechnologyControl(this);
    }
    public void setHighlight(bool state)
    {

        highlighted = state;
        highlightImage.enabled = state;


    }
}
