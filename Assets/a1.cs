using UnityEngine;

public class a1 : MonoBehaviour
{
    public float d = 5f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void FixedUpdate()
    {
        Vector3 b = new Vector3(d, rb.linearVelocity.y, rb.linearVelocity.z);
        rb.linearVelocity = b;
    }
}
