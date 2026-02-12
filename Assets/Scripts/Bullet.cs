using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody rb;
    private float speed = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        // Initialize velocity based on current forward direction
        rb.linearVelocity = transform.forward * speed;
    }

    /// <summary>
    /// Set the bullet's travel direction. Call this immediately after instantiating the bullet.
    /// </summary>
    public void SetDirection(Vector3 direction)
    {
        if (direction == Vector3.zero) return;
        direction = direction.normalized;
        transform.forward = direction;
        rb.linearVelocity = direction * speed;
    }

    void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.gameObject.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(1);
            }
            Destroy(gameObject);
            
        }
        else if(other.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
