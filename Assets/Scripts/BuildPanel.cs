using UnityEngine;
using UnityEngine.UI;

public class BuildPanel : MonoBehaviour
{
    public BuildItem buildData;
    void Start()
    {
        if(buildData != null)
        {
            transform.GetComponent<Image>().sprite = buildData.sprite;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
