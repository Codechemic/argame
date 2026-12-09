using UnityEngine;

public class BlockController : MonoBehaviour
{
    int lifetime = 1;
    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject, lifetime);
    }
}