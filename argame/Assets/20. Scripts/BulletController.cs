using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float speed = 2f;
    int lifetime = 5;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        Vector3 moveDir = transform.forward * Time.deltaTime * speed;
        rb.MovePosition(moveDir + rb.position);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}