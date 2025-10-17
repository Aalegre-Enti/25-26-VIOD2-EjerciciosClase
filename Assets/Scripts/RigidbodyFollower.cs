using UnityEngine;

public class RigidbodyFollower : MonoBehaviour
{
    public Transform target;
    Rigidbody rb;
    public float speed;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        Vector3 dir = target.position - rb.position;
        rb.linearVelocity = dir * speed * Time.deltaTime;
    }
}
