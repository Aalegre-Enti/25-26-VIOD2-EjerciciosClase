using UnityEngine;
using UnityEngine.InputSystem;

public class MouseToRaycast : MonoBehaviour
{
    public Camera cam;
    public LayerMask mask;

    private void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.value);

        Debug.DrawRay(ray.origin, ray.direction * 100, Color.red);
        //Debug.DrawRay(ray.origin, cam.transform.forward * 100, Color.yellow);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, mask))
        {
            transform.position = hit.point;
        }
    }
}
