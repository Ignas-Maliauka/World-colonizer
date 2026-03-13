using UnityEngine;
using UnityEngine.UI;

public class BuildCategoryPanel : MonoBehaviour
{
    public BuildCategory category;
    private GameManager gameManager;
    void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        //if (category != null)
        //{
        //    transform.GetComponent<Image>().sprite = buildData.sprite;
        //}
    }

    public void updateCategory()
    {
        gameManager.updateCategory(this);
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
