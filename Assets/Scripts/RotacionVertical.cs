using UnityEngine;
using UnityEngine.InputSystem;

public class RotacionVertical : MonoBehaviour
{
    InputSystem_Actions inputs;
    public float speed;
    void Start()
    {
        inputs = new InputSystem_Actions();
        inputs.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 look = inputs.Player.Look.ReadValue<Vector2>();

        transform.localEulerAngles += new Vector3(look.y * speed, 0, 0);
    }
}
