using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 3f;
    public float rotationSpeed = 700f;

    [Header("Separation Settings")]
    public float separationRadius = 1.5f;
    public float separationStrength = 2f;

    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        // Small random speed variation
        speed += Random.Range(-0.5f, 0.5f);
    }


    void Update()
    {

        if(player != null)
        {
            // Direction towards player (XZ only)
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f; // 🔒 lock vertical movement
        toPlayer = toPlayer.normalized;

        // Separation force (XZ only)
        Vector3 separation = Vector3.zero;
        Collider[] nearby = Physics.OverlapSphere(transform.position, separationRadius);

        foreach (Collider col in nearby)
        {
            if (col.gameObject != gameObject && col.CompareTag("Enemy"))
            {
                Vector3 away = transform.position - col.transform.position;
                away.y = 0f; // 🔒 lock vertical

                float distance = away.magnitude;
                if (distance > 0.001f)
                {
                    separation += away.normalized / distance;
                }
            }
        }

        separation *= separationStrength;

        // Final movement direction (XZ only)
        Vector3 moveDirection = (toPlayer + separation);
        moveDirection.y = 0f; // 🔒 extra safety
        moveDirection = moveDirection.normalized;

        // Move
        transform.position += moveDirection * speed * Time.deltaTime;

        // Rotate only around Y axis
        if (moveDirection != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                lookRotation,
                rotationSpeed * Time.deltaTime
            );
        }
        }

        
    }
}
