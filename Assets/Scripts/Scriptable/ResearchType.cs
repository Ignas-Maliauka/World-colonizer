using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NewResearch", menuName = "Research")]
public class ResearchType : ScriptableObject
{
    [SerializeField, HideInInspector] private Hash128 guid;
    public Hash128 Guid
    {
        get { return guid; }
    }

    public Categories researchCategory;
    public string researchName;
    public string researchDescription;
    public List<ResearchType> researchPrerequisites;
    public List<CostEntry> costList;
    public Image image;

    private Dictionary<Resource, int> Cost;
    public Dictionary<Resource, int> cost
    {
        get
        {
            if (Cost == null)
            {
                Cost = new Dictionary<Resource, int>();
                if(costList != null)
                {
                    foreach (CostEntry entry in costList)
                    {
                        if(entry.resource != null)
                        {
                            Cost[entry.resource] = entry.amount;
                        }
                    }
                }
                else
                {
                    Debug.LogWarning($"Cost list for research {researchName} is null.");
                }
            }
            return Cost;
        }
    }
    public int researchTime;

    [Header("Research effects")]
    public ModifierType modifierType = ModifierType.None;
    public float modifierValue = 0f;
    public BuildItem buildItem = null;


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
