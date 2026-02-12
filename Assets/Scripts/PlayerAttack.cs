using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform spawnPoint;

    // Time between shots in seconds
    public float fireRate = 0.2f;
    private float fireTimer = 0f;

    // Update is called once per frame
    void Update()
    {
        fireTimer += Time.deltaTime;
        if (fireTimer >= fireRate)
        {
            Shoot();
            fireTimer = 0f;
        }
    }

    void Shoot()
    {
        var bullet = Instantiate(bulletPrefab, spawnPoint.position, spawnPoint.rotation);
        var b = bullet.GetComponent<Bullet>();
        if (b != null)
        {
            b.SetDirection(spawnPoint.forward);
        }
    }
}
