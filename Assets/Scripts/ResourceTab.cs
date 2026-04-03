using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceTab : MonoBehaviour
{
    public static ResourceTab instance;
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
            transform.GetChild(i).gameObject.SetActive(true);
            transform.GetChild(i).transform.GetChild(1).GetComponent<Image>().sprite = resources[i].sprite;
            transform.GetChild(i).transform.GetChild(0).GetComponent<TextMeshPro>().text = resources[i].amount.ToString();
        }
        for (int i = 7; i >= resources.Count; i--)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
    }

}
