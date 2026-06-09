using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    public TechnologyManager technologyManager;

    [Header("Gameobjects")]
    [SerializeField] private Slider progressBar;
    [SerializeField] private GameObject joystick;

    private Coroutine progressCoroutine;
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
        extraButtonsPanel.SetActive(false);
        joystick.SetActive(false);

        optionsPanel.SetActive(true);
    }
    public void openResearch()
    {
        closeAll();
        extraButtonsPanel.SetActive(false);
        joystick.SetActive(false);

        technologyPanel.SetActive(true);
    }
    public void closeAll()
    {
        gridSystem.changedBuildFocus();
        gameObject.GetComponent<GameManager>().clearFocusBuild();
        //not the best implementation
        technologyManager.deselectedTechnology();

        buildButtonToOpen.SetActive(true);
        buildButtonToClose.SetActive(false);
        resourcePanel.SetActive(false);
        technologyPanel.SetActive(false);
        optionsPanel.SetActive(false);
        buildPanel.SetActive(false);

        extraButtonsPanel.SetActive(true);
        joystick.SetActive(true);
    }

    public void startProgressBar(float time, System.Action onProgression)
    {
        progressBar.gameObject.SetActive(true);
        progressBar.value = 0;

        if (progressCoroutine != null)
        {
            StopCoroutine(progressCoroutine);
        }
        progressCoroutine = StartCoroutine(startProgress(time, onProgression));

    }
    public void cancelProgressBar()
    {
        progressBar.gameObject.SetActive(false);
        if (progressCoroutine != null)
        {
            StopCoroutine(progressCoroutine);
        }
    }
    private IEnumerator startProgress(float time, System.Action onProgression)
    {
        while (true)
        {
            float elapsed = 0f;
            while (elapsed < time)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / time;

                progressBar.value = progress;

                yield return null;
            }

            onProgression.Invoke();
        }
    }

    public static void quitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}
