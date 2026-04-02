using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerClientController : MonoBehaviour
{
    Camera mainCamera;
    GameObject player;
    public float cameraPositionZ;
    private bool initialized = false;

    private void Start()
    {
        StartCoroutine(initialisation());

    }
    IEnumerator initialisation()
    {
        yield return null; yield return null; yield return null;
        mainCamera = Camera.main;
        player = gameObject;
        initialized = true;
    }
    private void LateUpdate()
    {
        if (initialized == false)
        {
            return;
        }
        if (mainCamera == null)
        {
            return;
        }
        Vector2 playerPos = player.transform.position;
        mainCamera.transform.position = new Vector3(playerPos.x, playerPos.y, cameraPositionZ);
    }
}
