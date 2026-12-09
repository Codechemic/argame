using UnityEngine;

public class WallHitEffect : MonoBehaviour
{
    public ParticleSystem effect;

    private void OnCollisionEnter(Collision collision)
    {
        ContactPoint contact = collision.contacts[0];
        effect.transform.position = contact.point;
        effect.transform.rotation = Quaternion.LookRotation(-contact.normal);
        effect.Play();
    }
}