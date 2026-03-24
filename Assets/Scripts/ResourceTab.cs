using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class ResourceTab : MonoBehaviour
{
    //IEnumerator Start()
    //{
    //    yield return new WaitUntil(() =>
    //        NetworkManager.Singleton.LocalClient.PlayerObject != null);

    //    player = NetworkManager.Singleton.LocalClient.PlayerObject.gameObject;
    //    playerInventory = player.GetComponent<PlayerInventory>();
    //    Debug.Log("Target player: " + player.name);
    //}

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
