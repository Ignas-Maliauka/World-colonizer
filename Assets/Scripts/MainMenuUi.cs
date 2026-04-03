using System;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;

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

    private async void Awake()
    {
        await LobbyManager.InitializeServices();

    }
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
    public static void quitGame()
    {
        Application.Quit();
    }
    public async void tryJoinHost()
    {
        buttonControlls.SetActive(false);
        playGamePanel.SetActive(false);
        hostPanel.SetActive(false);
        joinPanel.SetActive(false);

        joinWaitPanel.SetActive(true);


        string cleaned = new string(hostCode.text.Where(char.IsLetterOrDigit).ToArray());
        try
        {
            Debug.Log("Attempting to join host with code: " + cleaned + " lenght " + cleaned.Length);
            await LobbyManager.StartClientWithRelay(cleaned);
        }
        catch (Exception e)
        {
            joinPanel.SetActive(true);
            joinWaitPanel.SetActive(false);
            Debug.LogError(e);
            return;
        }

    }
    public async void tryHost()
    {
        buttonControlls.SetActive(false);
        playGamePanel.SetActive(false);
        hostPanel.SetActive(false);
        joinPanel.SetActive(false);

        hostWaitPanel.SetActive(true);


        string cleaned = new string(playerCount.text.Where(char.IsDigit).ToArray());

        if (!int.TryParse(cleaned, out int maxPlayers))
        {
            Debug.LogError("Invalid player count text");
            return;
        }
        if (maxPlayers <= 0 || maxPlayers > 8)
        {
            Debug.LogError("Invalid player count. Needs to be between 1-8");
        }
        try
        {
            await LobbyManager.StartHostWithRelay(maxPlayers);
            NetworkManager.Singleton.SceneManager.LoadScene("MainGame", LoadSceneMode.Single);
        }
        catch (Exception e)
        {
            hostPanel.SetActive(true);
            //hostWaitPanel.SetActive(false);
            Debug.LogError(e);
            return;
        }

    }

}
