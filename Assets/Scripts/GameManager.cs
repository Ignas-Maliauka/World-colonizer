using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public BuildItem focusBuild;
    public Vector3Int ghostBuildingPosition;


    private BuildPanel selectedPanel;
    public Categories selectedCategory = Categories.None;
    private BuildCategoryPanel selectedCategoryPanel;
    [SerializeField] private GameObject buildPanel;
    [SerializeField] private GameObject buildInfoPanel;
    private GameObject previousSelectedCategory;
    private GridPlacement gridSystem;

    public float cycleTimer = 300;




    void Start()
    {
        gridSystem = GetComponent<GridPlacement>();
    }
    private void Update()
    {
        if (cycleTimer > 0)
        {
            cycleTimer -= Time.deltaTime;

        }
        else if (cycleTimer < 0)
        {
            startRaidCycle();
        }
    }
    private void startRaidCycle()
    {
        cycleTimer = 0;
        Debug.Log("Raid cycle started");
    }
    public void updateFocusBuild(BuildPanel panel)
    {
        if (selectedPanel == panel)
        {
            selectedPanel = null;
            focusBuild = null;
            panel.deselectPanel();
        }
        else if (selectedPanel != null)
        {
            selectedPanel.deselectPanel();
        }
        else
        {
            updateInfoPanel(panel.buildData);
            selectedPanel = panel;
            focusBuild = panel.buildData;
            panel.selectPanel();
        }
        gridSystem.changedBuildFocus();
    }
    public void clearFocusBuild()
    {
        if (selectedPanel != null)
        {
            selectedPanel.deselectPanel();
        }
        focusBuild = null;
        selectedPanel = null;
    }
    public void updateCategory(BuildCategoryPanel panel)
    {
        if (selectedCategory != panel.category)
        {
            if (selectedCategoryPanel != null)
            {
                selectedCategoryPanel.deselectPanel();
            }
            updateCategoryPanel(panel.category);
            selectedCategory = panel.category;
            panel.selectPanel();
            selectedCategoryPanel = panel;


            gridSystem.changedBuildFocus();
        }
    }
    private void updateCategoryPanel(Categories category)
    {
        Transform foundCategory = buildPanel.transform.Find(category.ToString());
        if (foundCategory != null)
        {
            if (previousSelectedCategory != null)
            {
                previousSelectedCategory.SetActive(false);
            }
            foundCategory.gameObject.SetActive(true);
            previousSelectedCategory = foundCategory.gameObject;
        }
        else
        {
            Exception ex = new Exception("Category not found: " + category.ToString());
            Debug.LogException(ex);
        }
    }
    private void updateInfoPanel(BuildItem buildData)
    {
        buildInfoPanel.transform.Find("Build Name").GetComponent<TMPro.TMP_Text>().text = buildData.name;
        buildInfoPanel.transform.Find("Build Description").GetComponent<TMPro.TMP_Text>().text = buildData.description;
        buildInfoPanel.transform.Find("Build Cost").GetComponent<TMPro.TMP_Text>().text = "Cost: " + string.Join(", ", buildData.costList.ConvertAll(c => c.resource.resourceName + ": " + c.amount)); ;
    }
    private void updateInfoPanel()
    {
        buildInfoPanel.transform.Find("Build Name").GetComponent<TMPro.TMP_Text>().text = "";
        buildInfoPanel.transform.Find("Build Description").GetComponent<TMPro.TMP_Text>().text = "";
        buildInfoPanel.transform.Find("Build Cost").GetComponent<TMPro.TMP_Text>().text = "";
    }
}
