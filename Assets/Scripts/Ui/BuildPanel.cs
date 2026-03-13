using UnityEngine;
using UnityEngine.UI;

public class BuildPanel : MonoBehaviour
{
    public BuildItem buildData;
    private GameManager gameManager;
    void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        if (buildData != null)
        {
            transform.GetComponent<Image>().sprite = buildData.sprite;
        }
    }

    public void updateFocusBuild()
    {
        gameManager.updateFocusBuild(this);
    }
    public void selectPanel()
    {
        transform.parent.GetComponent<Image>().enabled = true;
    }
    public void deselectPanel()
    {
        transform.parent.GetComponent<Image>().enabled = false;

    }
}
