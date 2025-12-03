using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject collectiblePrefab; 
    [SerializeField] private GameObject obstaclePrefab;    

    [Header("Spawn Settings")]
    [SerializeField] private float spawnRange = 5f;
    [SerializeField] private float spawnInterval = 1.5f;

    private void Start()
    {
        if (collectiblePrefab == null || obstaclePrefab == null)
        {
            Debug.LogError("Spawner ERROR: Assign collectiblePrefab and obstaclePrefab!");
            enabled = false;
            return;
        }

        // Start infinite spawning
        InvokeRepeating(nameof(SpawnRandomObject), 1f, spawnInterval);
    }

    private void SpawnRandomObject()
    {
        // Stop if game is over
        if (GameManager.instance != null && GameManager.instance.gameOver)
            return;

        // Pick: 0 = collectible, 1 = obstacle
        GameObject obj = (Random.value < 0.5f)
            ? collectiblePrefab
            : obstaclePrefab;

        // Random spawn point inside range
        Vector3 spawnPos = new Vector3(
            Random.Range(-spawnRange, spawnRange),
            Random.Range(-spawnRange, spawnRange),
            0f
        );

        Instantiate(obj, spawnPos, Quaternion.identity);
    }
}
