using UnityEngine;

public class b : MonoBehaviour
{
    public GameObject a;
    public float c = 5f; 

    private Vector3 d;

    void Start()
    {
        d    = transform.position;
    }

    void Update()
    {
        float e = Vector3.Distance(transform.position, d);
        if (e >= c)
        {
            SpawnObject();
        }
    }

    void SpawnObject()
    {
        Instantiate(a, transform.position, Quaternion.identity);
        d = transform.position;
    }
}
