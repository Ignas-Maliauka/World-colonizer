using UnityEngine;

public class UiManager : MonoBehaviour
{
    public GameObject buildCategoryPanel;
    public GameObject buildPanel;
    public GameObject buildIconPrefab;



    //public void createBuildPanel(BuildCategory category, BuildItem buildData)
    //{
    //    for(int i = buildCategoryPanel.transform.childCount; i > 0; i--)
    //    {
    //        if(buildCategoryPanel.transform.GetChild(i-1).gameObject.name == category.ToString())
    //        {
    //            GameObject newPanel = Instantiate(buildIconPrefab, buildPanel.transform.GetChild(i - 1).transform);
                
    //            newPanel.GetComponent<BuildPanel>().buildData = buildData;
    //            break;
    //        }
    //    }
    //    createBuildCategory(category, buildData);
    //}
    //public void createBuildCategory(BuildCategory category, BuildItem buildData)
    //{
    //    GameObject newCategory = Instantiate(buildIconPrefab, buildCategoryPanel.transform);
    //    newCategory.name = category.ToString();
    //    GameObject newPanel = Instantiate(buildIconPrefab, buildPanel.transform);
    //    newPanel.name = category.ToString();
    //    createBuildPanel(category, buildData);
    //}
}
