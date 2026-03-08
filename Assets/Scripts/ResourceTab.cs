using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class ResourceTab : MonoBehaviour
{
    GameObject player;
    PlayerInventory playerInventory;
    private int resourceDifferences = -1;
    IEnumerator Start()
    {
        yield return new WaitUntil(() =>
            NetworkManager.Singleton.LocalClient.PlayerObject != null);

        player = NetworkManager.Singleton.LocalClient.PlayerObject.gameObject;
        playerInventory = player.GetComponent<PlayerInventory>();
        Debug.Log("Target player: " + player.name);
    }
    private void Update()
    {
        if (player == null)
        {
            return;
        }
        if(playerInventory.resources.Count != resourceDifferences)
        {
            resourceDifferences = playerInventory.resources.Count;
            for(int i = 0; i < resourceDifferences; i++)
            {
                transform.GetChild(i).gameObject.SetActive(true);
                transform.GetChild(i).transform.GetChild(1).GetComponent<Image>().sprite = playerInventory.resources[i].sprite;
                transform.GetChild(i).transform.GetChild(0).GetComponent<TextMeshPro>().text = playerInventory.resources[i].count.ToString();

            }
            for (int i = 7; i >= resourceDifferences; i--)
            {
                transform.GetChild(i).gameObject.SetActive(false);
            }
        }
        playerInventory.resources.ForEach(resource =>
        {
            if(resource != null)
            {
                Debug.Log("Resource: " + resource.name);
            }
        });
    }


}
