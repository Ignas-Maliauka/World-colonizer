using TMPro;
using UnityEngine;

public class UiManager : MonoBehaviour
{
    [SerializeField] private GameObject buildPanel;
    [SerializeField] private GameObject buildButtonToOpen;
    [SerializeField] private GameObject buildButtonToClose;

    public bool buildMenuOpen = false;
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
    }


}
