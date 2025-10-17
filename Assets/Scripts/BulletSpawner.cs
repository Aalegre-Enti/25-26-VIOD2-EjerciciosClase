using UnityEngine;
using UnityEngine.InputSystem;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bullet;
    public float force;
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            GameObject newBullet = Instantiate(bullet, transform.position, transform.rotation);
            Destroy(newBullet, 5);
            newBullet.GetComponent<Rigidbody>().AddForce(transform.forward * force);
        }
    }
}
