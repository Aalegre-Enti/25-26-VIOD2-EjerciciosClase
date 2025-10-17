using System.Collections;
using UnityEngine;

public class Diana : MonoBehaviour
{
    public int points = 100;
    public bool destroy;
    public GameObject destroyed;
    MeshRenderer rend;
    Collider coll;

    private void Start()
    {
        rend = GetComponent<MeshRenderer>();
        coll = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Bullet")
        {
            GameManager.instance.AddPoints(points);
            if (destroy)
            {
                Instantiate(destroyed, transform.position, transform.rotation);
                rend.enabled = false;
                coll.enabled = false;
                StartCoroutine(Reactivate_Corutine());
            }
        }
    }

    IEnumerator Reactivate_Corutine()
    {
        yield return new WaitForSeconds(3f);
        rend.enabled = true;
        coll.enabled = true;
    }
}
