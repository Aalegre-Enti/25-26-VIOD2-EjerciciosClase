using UnityEngine;
using UnityEngine.InputSystem;

public class RotacionHorizontal : MonoBehaviour
{
    public float speed;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        Vector2 delta = Mouse.current.delta.ReadValue();

        transform.localEulerAngles += new Vector3(0, delta.x, 0) * speed;
    }
}
