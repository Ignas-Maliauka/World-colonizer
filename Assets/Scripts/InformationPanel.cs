using UnityEngine;
using static UnityEngine.TerrainTools.PaintContext;

public class InformationPanel : MonoBehaviour
{
    public static InformationPanel instance;
    public GameObject informationPanel;
    public TMPro.TextMeshProUGUI informationText;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(instance);
        }
        else
        {
            instance = this;
        }
    }
    public void updateInformation(string information)
    {
        CancelInvoke();
        informationPanel.SetActive(true);
        informationText.text = information;
        Invoke("disablePanel", 3f);
    }
    private void disablePanel()
    {
        informationPanel.SetActive(false);
    }
}
