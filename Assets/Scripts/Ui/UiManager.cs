using TMPro;
using UnityEngine;

public class UiManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject buildPanel;
    [SerializeField] private GameObject buildButtonToOpen;
    [SerializeField] private GameObject buildButtonToClose;
    [SerializeField] private GameObject resourcePanel;
    [SerializeField] private GameObject extraButtonsPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject technologyPanel;

    [Header("Game Code")]
    [SerializeField] private TextMeshProUGUI gameCodeText;
    private GridPlacement gridSystem;
    private void Start()
    {
        gridSystem = GetComponent<GridPlacement>();
        gameCodeText.text = LobbyManager.joinCode;
    }
    public void openBuildMenu()
    {
        closeAll();
        extraButtonsPanel.SetActive(false);
        buildPanel.SetActive(true);
        buildButtonToOpen.SetActive(false);
        buildButtonToClose.SetActive(true);
        resourcePanel.SetActive(true);
    }

    public void openOptions()
    {
        closeAll();
        optionsPanel.SetActive(true);
    }
    public void openResearch()
    {
        closeAll();
        technologyPanel.SetActive(true);
    }
    public void closeAll()
    {
        gridSystem.changedBuildFocus();

        buildButtonToOpen.SetActive(true);
        buildButtonToClose.SetActive(false);
        resourcePanel.SetActive(false);
        technologyPanel.SetActive(false);
        optionsPanel.SetActive(false);
        buildPanel.SetActive(false);

        extraButtonsPanel.SetActive(true);
    }

    public static void quitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}
