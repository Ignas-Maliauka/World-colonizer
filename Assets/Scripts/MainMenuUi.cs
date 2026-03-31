using TMPro;
using UnityEngine;

public class MainMenuUi : MonoBehaviour
{
    [Header("Main Menu Panels")]
    [SerializeField] private GameObject buttonControlls;
    [SerializeField] private GameObject playGamePanel;
    [SerializeField] private GameObject hostPanel;
    [SerializeField] private GameObject joinPanel;

    [Header("Join Panel")]
    [SerializeField] private TextMeshProUGUI hostCode;
    [SerializeField] private TextMeshProUGUI passwordClient;
    [SerializeField] private GameObject joinWaitPanel;

    [Header("Host Panel")]
    [SerializeField] private TextMeshProUGUI playerCount;
    [SerializeField] private TextMeshProUGUI passwordHost;
    [SerializeField] private GameObject hostWaitPanel;


    public void goToMainScreen()
    {
        buttonControlls.SetActive(true);
        playGamePanel.SetActive(false);
        hostPanel.SetActive(false);
        joinPanel.SetActive(false);
    }
    public void goToPlayGamePanel()
    {
        buttonControlls.SetActive(false);
        playGamePanel.SetActive(true);
        hostPanel.SetActive(false);
        joinPanel.SetActive(false);
    }
    public void goToHostPanel()
    {
        buttonControlls.SetActive(false);
        playGamePanel.SetActive(false);
        hostPanel.SetActive(true);
        joinPanel.SetActive(false);
    }
    public void goToJoinPanel()
    {
        buttonControlls.SetActive(false);
        playGamePanel.SetActive(false);
        hostPanel.SetActive(false);
        joinPanel.SetActive(true);
    }
    public void quitGame()
    {
        Application.Quit();
    }
    public void tryJoinHost()
    {
        buttonControlls.SetActive(false);
        playGamePanel.SetActive(false);
        hostPanel.SetActive(false);
        joinPanel.SetActive(false);

        joinWaitPanel.SetActive(true);
        try
        {
            LobbyManager.InitializeServices();
            LobbyManager.StartClientWithRelay(hostCode.text);
        }
        catch (System.Exception e)
        {
            joinPanel.SetActive(true);
            joinWaitPanel.SetActive(false);
            Debug.Log(e);
            return;
        }

    }
    public void tryHost()
    {
        buttonControlls.SetActive(false);
        playGamePanel.SetActive(false);
        hostPanel.SetActive(false);
        joinPanel.SetActive(false);

        hostWaitPanel.SetActive(true);
        try
        {
            int maxPlayers = int.Parse(playerCount.text);
            LobbyManager.InitializeServices();
            LobbyManager.StartHostWithRelay(maxPlayers);

        }
        catch (System.Exception e)
        {
            hostPanel.SetActive(true);
            hostWaitPanel.SetActive(false);
            Debug.Log(e);
            return;
        }
        
    }

}
