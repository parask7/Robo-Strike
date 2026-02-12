using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy") || other.gameObject.CompareTag("Wall"))
        {
            // For now, just destroy the player object. You can replace this with a death animation or respawn logic later.
            Destroy(gameObject);
        }
    }
}
