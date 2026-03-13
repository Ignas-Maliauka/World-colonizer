using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "NewBuild", menuName = "New Build")]
public class BuildItem : ScriptableObject
{
    public BuildCategory category;
    public string buildName;
    public Sprite sprite;
    public GameObject prefab;
    public string description;
    public Dictionary<Resource, int> cost;
    public float buildTime;
    public float buildHealth;
}
public enum BuildCategory
{
    Gathering,
    Production,
    Storage,
    Logistics,
    Military,
    Research,
    None
}