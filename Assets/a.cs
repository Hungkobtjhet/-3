using UnityEngine;

public class a : MonoBehaviour
{
    public float d = 5f;
    public float b = 5f;
    private Rigidbody rb;
    private bool c = false;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            c = true;
        }
    }

    void FixedUpdate()
    {
        Vector3 e = new Vector3(d, rb.linearVelocity.y, rb.linearVelocity.z);
        if (c)
        {
            e.y = b; 
            c = false;
        }
        rb.linearVelocity = e;
    }
}
