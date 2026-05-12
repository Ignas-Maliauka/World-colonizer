using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceTab : MonoBehaviour
{
    public static ResourceTab instance;
    public TextMeshProUGUI[] resourceNameText;
    public Image[] resourceImage;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    public void updateResources(List<Resource> resources)
    {
        for (int i = 0; i < resources.Count; i++)
        {
            resourceImage[i].enabled = true;
            resourceImage[i].sprite = resources[i].sprite;
            resourceNameText[i].enabled = true;
            resourceNameText[i].text = resources[i].amount.ToString();
        }

    }

}
