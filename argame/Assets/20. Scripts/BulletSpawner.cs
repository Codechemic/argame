using UnityEngine;
using TMPro;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bulletprefab;
    public Transform firepoint;
    public TextMeshProUGUI bulletText;
    GameObject bullet;
    int fireCount = 0;

    void Start()
    {
        bulletText.text = "10/10";
    }

    public void Fire()
    {
        if (fireCount == 10) return;

        bullet = Instantiate(bulletprefab, firepoint.position, firepoint.rotation);
        fireCount++;
        bulletText.text = $"{10-fireCount}/10";
    }
}