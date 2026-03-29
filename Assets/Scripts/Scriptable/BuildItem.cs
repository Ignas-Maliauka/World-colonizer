using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu(fileName = "NewBuild", menuName = "New Build")]
public class BuildItem : ScriptableObject
{
    public Categories category;
    public string buildName;
    public Sprite sprite;
    public GameObject prefab;
    public string description;
    public float buildTime;
    public float buildHealth;
    public List<CostEntry> costList;
    private Dictionary<Resource, int> Cost;
    public Dictionary<Resource, int> cost 
    {
        get
        {
            if (Cost == null)
            {
                Cost = new Dictionary<Resource, int>();
                foreach (var entry in costList)
                {
                    Cost[entry.resource] = entry.amount;
                }
            }
            return Cost;
        }
    }
    
   



}
[System.Serializable]
public struct CostEntry
{
    public Resource resource;
    public int amount;
}
public enum Categories
{
    Gathering,
    Production,
    Logistics,
    Defense,
    Upgrades,
    Worker,
    Power,
    None
}