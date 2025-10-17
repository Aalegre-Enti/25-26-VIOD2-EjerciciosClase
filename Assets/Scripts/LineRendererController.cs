using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
[ExecuteAlways]
public class LineRendererController : MonoBehaviour
{
    LineRenderer line;
    public Transform start;
    public Transform end;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        line = GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        line.SetPosition(0, start.position);
        line.SetPosition(1, end.position);
    }
}
