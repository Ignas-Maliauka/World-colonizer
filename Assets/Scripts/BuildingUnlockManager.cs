using System.Collections.Generic;
using UnityEngine;

public class BuildingUnlockManager : MonoBehaviour
{
    public List<BuildItem> buildItems = new List<BuildItem>();
    public List<GameObject> categories = new List<GameObject>();
    public GameObject buildPrefab;
    private void Start()
    {
        instantiateBuilds();
    }
    public void unlockBuildItem(BuildItem buildItem)
    {
        if (!buildItems.Contains(buildItem))
        {
            buildItems.Add(buildItem);
            addNewBuild(buildItem);
        }
    }

    public void addNewBuild(BuildItem buildItem)
    {

        foreach (GameObject category in categories)
        {
            if (category.name == buildItem.category.ToString())
            {
                Instantiate(buildPrefab, category.transform).GetComponentInChildren<BuildPanel>().buildData = buildItem;
                break;
            }
        }

    }

    private void instantiateBuilds()
    {
        foreach (BuildItem buildItem in buildItems)
        {
            foreach (GameObject category in categories)
            {
                if (category.name == buildItem.category.ToString())
                {
                    Instantiate(buildPrefab, category.transform).GetComponentInChildren<BuildPanel>().buildData = buildItem;
                    break;
                }
            }
        }
    }





}
