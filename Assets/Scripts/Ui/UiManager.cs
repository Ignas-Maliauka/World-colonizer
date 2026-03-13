using TMPro;
using UnityEngine;

public class UiManager : MonoBehaviour
{
    [SerializeField] private GameObject buildPanel;
    [SerializeField] private GameObject buildButtonToOpen;
    [SerializeField] private GameObject buildButtonToClose;


    private GridPlacement gridSystem;
    public bool buildMenuOpen = false;
    private void Start()
    {
        gridSystem = GetComponent<GridPlacement>();
    }
    public void toggleBuildMenu()
    {
        buildMenuOpen = !buildMenuOpen;
        buildPanel.SetActive(buildMenuOpen);
        if(buildMenuOpen)
        {
            buildButtonToOpen.SetActive(false);
            buildButtonToClose.SetActive(true);
        }
        else
        {
            buildButtonToOpen.SetActive(true);
            buildButtonToClose.SetActive(false);
        }
        gridSystem.changedBuildFocus();
    }


}
