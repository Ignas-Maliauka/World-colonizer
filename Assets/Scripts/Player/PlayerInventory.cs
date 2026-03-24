using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<Resource> resources = new List<Resource>();
    private ResourceTab resourceTab;
    void Start()
    {
        resourceTab = GameObject.Find("Resource Tab").GetComponent<ResourceTab>();
    }

    void Update()
    {

    }
    public bool addResource(Resource resource, int amount)
    {
        int index = resources.FindIndex(x => x == resource);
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