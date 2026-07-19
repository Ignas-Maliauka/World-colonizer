using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreateTechnologyTree : MonoBehaviour
{
    [Header("UI References and prefabs")]
    [SerializeField] private GameObject researchPanel;
    [SerializeField] private GameObject nodePanel;
    [SerializeField] private GameObject linePanel;
    [SerializeField] private GameObject researchBlockPrefab;
    [SerializeField] private GameObject linePrefab;

    private Dictionary<ResearchType, int> depthCache = new();
    private Dictionary<ResearchType, int> depths = new();
    // Final positions
    private Dictionary<ResearchType, Vector2> positions = new();
    private float nextAvailableRow = 0;
    public void GenerateLayout(List<ResearchType> researchList)
    {
        depthCache.Clear();
        depths.Clear();
        positions.Clear();

        nextAvailableRow = 0;

        foreach (ResearchType tech in researchList)
        {
            depths[tech] = GetDepth(tech);
        }

        Dictionary<int, List<ResearchType>> columns = new();
        foreach (var tech in researchList)
        {
            int column = depths[tech];

            if (!columns.ContainsKey(column))
            {
                columns[column] = new();
            }

            columns[column].Add(tech);
        }

        //roots
        if (columns.TryGetValue(0, out List<ResearchType> roots))
        {
            foreach (ResearchType root in roots)
            {
                positions[root] = new Vector2(0, nextAvailableRow);

                nextAvailableRow++;
            }
        }


        // Place remaining columns
        foreach (KeyValuePair<int, List<ResearchType>> column in columns.OrderBy(x => x.Key))
        {
            if (column.Key == 0)
                continue;


            foreach (ResearchType tech in column.Value)
            {
                float targetRow = GetAveragePrerequisiteRow(tech);
                float finalRow = FindAvailableRow(tech, targetRow);

                positions[tech] = new Vector2(column.Key, finalRow);
            }
        }

        generateTechPrefabs(positions);
    }
    private void generateTechPrefabs(Dictionary<ResearchType, Vector2> positions)
    {
        researchPanel.GetComponent<RectTransform>().sizeDelta = new Vector2(depths.Values.Max() * 300 + 150, (nextAvailableRow - 1) * 300 + 100);

        Dictionary<ResearchType, RectTransform> nodeRects = new();
        foreach (KeyValuePair<ResearchType, Vector2> position in positions)
        {
            Vector2 UiPosition = new Vector2(position.Value.x * 300, -1 * (position.Value.y * 300));

            GameObject instantiatedNode = Instantiate(researchBlockPrefab, nodePanel.transform);
            instantiatedNode.GetComponent<ResearchNode>().research = position.Key;
            instantiatedNode.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = position.Key.researchName;
            instantiatedNode.transform.GetChild(0).GetComponent<Image>().sprite = position.Key.image;

            instantiatedNode.GetComponent<RectTransform>().pivot = new Vector2(0, 1f);
            instantiatedNode.GetComponent<RectTransform>().anchorMin = new Vector2(0, 1f);
            instantiatedNode.GetComponent<RectTransform>().anchorMax = new Vector2(0, 1f);


            RectTransform rect = instantiatedNode.GetComponent<RectTransform>();
            rect.anchoredPosition = UiPosition;
            nodeRects[position.Key] = rect;

        }
        foreach (ResearchType tech in positions.Keys)
        {
            foreach (ResearchType prereq in tech.researchPrerequisites)
            {
                DrawLine(nodeRects[prereq], nodeRects[tech]);
            }
        }
    }
    public void DrawLine(RectTransform from, RectTransform to)
    {
        GameObject line = Instantiate(linePrefab, linePanel.transform);

        RectTransform lineRect = line.GetComponent<RectTransform>();

        Vector3[] fromCorners = new Vector3[4];
        Vector3[] toCorners = new Vector3[4];

        from.GetWorldCorners(fromCorners);
        to.GetWorldCorners(toCorners);

        Vector3 startWorld = (fromCorners[2] + fromCorners[3]) / 2;
        Vector3 endWorld = (toCorners[0] + toCorners[1]) / 2;


        Vector2 start = linePanel.transform.InverseTransformPoint(startWorld);
        Vector2 end = linePanel.transform.InverseTransformPoint(endWorld);


        Vector2 direction = end - start;

        lineRect.anchoredPosition = (start + end) / 2;
        lineRect.sizeDelta = new Vector2(direction.magnitude, 8);
        lineRect.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }
    private int GetDepth(ResearchType tech)
    {
        if (depthCache.TryGetValue(tech, out int value))
            return value;


        int depth;

        if (tech.researchPrerequisites.Count == 0)
        {
            depth = 0;
        }
        else
        {
            depth = tech.researchPrerequisites.Max(GetDepth) + 1;
        }


        depthCache[tech] = depth;

        return depth;
    }


    private float GetAveragePrerequisiteRow(ResearchType tech)
    {
        if (tech.researchPrerequisites.Count == 0)
            return nextAvailableRow;


        float total = 0;

        foreach (ResearchType prereq in tech.researchPrerequisites)
        {
            total += positions[prereq].y;
        }


        return total / tech.researchPrerequisites.Count;
    }

    private float FindAvailableRow(ResearchType tech, float wantedRow)
    {
        float row = wantedRow;

        bool occupied;
        do
        {
            occupied = false;

            foreach (var existing in positions)
            {
                // same column
                if (depths[existing.Key] != depths[tech])
                {
                    continue;
                }


                if (Mathf.Approximately(existing.Value.y, row))
                {
                    occupied = true;
                    row += 1;
                    break;
                }
            }


        } while (occupied);


        return row;
    }
}
