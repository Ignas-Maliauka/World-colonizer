using UnityEngine;

public class PlayerClientController : MonoBehaviour
{
    Camera mainCamera;
    GameObject player;
    public float cameraPositionZ;
    private void Start()
    {
        mainCamera = Camera.main;
        player = gameObject;
    }
    private void LateUpdate()
    {
        if (mainCamera == null)
        {
            return;
        }
        Vector2 playerPos = player.transform.position;
        mainCamera.transform.position = new Vector3(playerPos.x, playerPos.y, cameraPositionZ);
    }
}
