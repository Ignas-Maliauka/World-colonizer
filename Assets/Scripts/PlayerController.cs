using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Vector2 moveInput;
    void Update()
    {
        movePlayer(moveInput);
    }
    public void movePlayer(Vector2 moveInput)
    {
        transform.Translate(moveInput * Time.deltaTime * 5f);
    }
    public void moveInputSet(Vector2 input)
    {
        moveInput = input;
    }
}
