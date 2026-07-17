using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class CreateTechnologyTree : MonoBehaviour
{
    private readonly Dictionary<ResearchType, int> _depthCache = new();
    [SerializeField] private GameObject technologyPanel;
    public int GetDepth(ResearchType tech)
    {
        if (_depthCache.TryGetValue(tech, out int depth))
            return depth;

        depth = tech.researchPrerequisites.Count == 0
            ? 0
            : tech.researchPrerequisites.Max(GetDepth) + 1;

        _depthCache[tech] = depth;
        return depth;
    }

    public void reloadTechnologyTree(List<ResearchType> researchList)
    {
        Dictionary<ResearchType, int> researchListDepth = new();
        foreach (ResearchType tech in researchList)
        {
            researchListDepth[tech] = GetDepth(tech);
        }

    }
}
