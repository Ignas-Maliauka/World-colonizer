using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class PlayerInventory : MonoBehaviour
{
    [System.NonSerialized]
    public List<Resource> resources = new List<Resource>();

    public ResourceTab resourceTab;
    void Start()
    {
        StartCoroutine(initialisation());
    }

    IEnumerator initialisation()
    {
        yield return new WaitUntil(() => ResourceTab.instance != null);
        resourceTab = ResourceTab.instance;
    }
    public bool addResource(Resource resource, int amount)
    {
        int index = resources.FindIndex(x => x == resource);
        Debug.Log(resourceTab);
        if (index != -1)
        {
            resources[index].amount += amount;
            resourceTab.updateResources(resources);
            return true;
        }
        else if (resources.Count! < 8)
        {
            resources.Add(resource);
            resources.Last().amount = amount;
            resourceTab.updateResources(resources);
            return true;
        }
        return false;
    }
    public bool removeResource(List<Resource> reductionResources)
    {
        foreach (Resource reduction in reductionResources)
        {
            resources.Find(x => x == reduction).amount -= reduction.amount;
        }
        resourceTab.updateResources(resources);
        return true;
    }
}