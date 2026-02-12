using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject enemyPrefab;
    public Transform player;

    [Header("Arena Walls (4 Colliders)")]
    public Collider wallLeft;
    public Collider wallRight;
    public Collider wallFront;
    public Collider wallBack;

    [Header("Spawn Settings")]
    public float spawnInterval = 3f;
    public int enemiesPerWave = 2;
    public int maxEnemiesInArena = 10;

    [Header("Ground Settings")]
    public LayerMask groundLayer;
    public float rayHeight = 50f;
    public float spawnHeightOffset = 0.5f;

    [Header("Wall Padding")]
    public float wallPadding = 1.0f; // distance from walls to avoid spawning too close

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            int currentEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;

            if (currentEnemies < maxEnemiesInArena)
            {
                int canSpawn = maxEnemiesInArena - currentEnemies;
                int spawnCount = Mathf.Min(enemiesPerWave, canSpawn);

                for (int i = 0; i < spawnCount; i++)
                {
                    Vector3 spawnPos = GetValidSpawnPosition();
                    Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
                }
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    Vector3 GetValidSpawnPosition()
    {
        // Compute arena bounds from 4 walls
        float minX = Mathf.Min(
            wallLeft.bounds.max.x,
            wallRight.bounds.max.x,
            wallFront.bounds.max.x,
            wallBack.bounds.max.x
        );

        float maxX = Mathf.Max(
            wallLeft.bounds.min.x,
            wallRight.bounds.min.x,
            wallFront.bounds.min.x,
            wallBack.bounds.min.x
        );

        float minZ = Mathf.Min(
            wallLeft.bounds.max.z,
            wallRight.bounds.max.z,
            wallFront.bounds.max.z,
            wallBack.bounds.max.z
        );

        float maxZ = Mathf.Max(
            wallLeft.bounds.min.z,
            wallRight.bounds.min.z,
            wallFront.bounds.min.z,
            wallBack.bounds.min.z
        );

        // Apply padding so we don't spawn inside walls
        minX += wallPadding;
        maxX -= wallPadding;
        minZ += wallPadding;
        maxZ -= wallPadding;

        for (int attempts = 0; attempts < 30; attempts++)
        {
            float x = Random.Range(minX, maxX);
            float z = Random.Range(minZ, maxZ);

            Vector3 rayStart = new Vector3(x, rayHeight, z);

            if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, rayHeight * 2f, groundLayer))
            {
                return hit.point + Vector3.up * spawnHeightOffset;
            }
        }

        // Fallback: center of arena
        Vector3 center = new Vector3((minX + maxX) * 0.5f, rayHeight, (minZ + maxZ) * 0.5f);
        if (Physics.Raycast(center, Vector3.down, out RaycastHit hit2, rayHeight * 2f, groundLayer))
        {
            return hit2.point + Vector3.up * spawnHeightOffset;
        }

        return Vector3.zero;
    }
}
