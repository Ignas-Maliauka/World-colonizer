using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ResourceTab : MonoBehaviour
{

    void Start()
    {
        Invoke("test", 30);
    }


    void test()
    {
        ulong localClientId = NetworkManager.Singleton.LocalClientId;

        var playerObject = NetworkManager.Singleton

            .ConnectedClients[localClientId]
            .PlayerObject;

        var player = playerObject.GetComponent<PlayerController>();

        Debug.Log(player);
    }
}
