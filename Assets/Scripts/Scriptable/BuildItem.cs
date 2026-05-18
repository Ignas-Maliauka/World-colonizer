using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
[CreateAssetMenu(fileName = "NewBuild", menuName = "New Build")]
public class BuildItem : ScriptableObject
{
    [SerializeField] private Hash128 guid;
    public Hash128 Guid
    {
       
        get {
            if (!guid.isValid){
                Debug.LogError($"BuildItem {buildName} has an invalid GUID. Please reimport the asset to generate a new GUID.");
            }
            return guid;
        
        }
    }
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


#if UNITY_EDITOR
    private void OnValidate()
    {

        if (guid.isValid)
        {
            return;
        }

        string path = AssetDatabase.GetAssetPath(this);
        string stringGuid = AssetDatabase.AssetPathToGUID(path);

        guid = Hash128.Parse(stringGuid);

        EditorUtility.SetDirty(this);
    }
#endif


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