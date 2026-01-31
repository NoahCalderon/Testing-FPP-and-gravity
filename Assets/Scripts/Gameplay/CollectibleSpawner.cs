using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Spawns collectibles using object pooling
/// Uses weighted random distribution for variety
/// </summary>
public class CollectibleSpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnableItem
    {
        public GameObject prefab;
        [Range(0, 100)]
        public float weight = 50f; // Higher = more common
    }

    [SerializeField] private SpawnableItem[] spawnableItems;
    [SerializeField] private int initialPoolSize = 20;
    [SerializeField] private int maxPoolSize = 50;
    [SerializeField] private float spawnRadius = 10f;
    [SerializeField] private int spawnCount = 15;
    [SerializeField] private LayerMask groundLayer;

    private Dictionary<GameObject, ObjectPool<Transform>> pools;
    private List<Transform> activeCollectibles;

    void Awake()
    {
        InitializePools();
        activeCollectibles = new List<Transform>();
    }

    void Start()
    {
        SpawnCollectibles(spawnCount);
    }

    private void InitializePools()
    {
        pools = new Dictionary<GameObject, ObjectPool<Transform>>();

        foreach (var item in spawnableItems)
        {
            if (item.prefab != null)
            {
                var pool = new ObjectPool<Transform>(
                    item.prefab.transform,
                    initialPoolSize,
                    maxPoolSize,
                    transform
                );
                pools.Add(item.prefab, pool);
            }
        }
    }

    public void SpawnCollectibles(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 position = GetRandomSpawnPosition();
            GameObject prefab = GetWeightedRandomPrefab();

            if (pools.TryGetValue(prefab, out var pool))
            {
                Transform collectible = pool.Get(position, Quaternion.identity);
                if (collectible != null)
                {
                    activeCollectibles.Add(collectible);

                    // Setup collection callback
                    var powerUp = collectible.GetComponent<PowerUp>();
                    if (powerUp != null)
                    {
                        powerUp.OnExpired += OnCollectibleExpired;
                    }
                }
            }
        }
    }

    private Vector3 GetRandomSpawnPosition()
    {
        // Random position in radius
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        Vector3 position = new Vector3(randomCircle.x, 10f, randomCircle.y);

        // Raycast down to find ground
        if (Physics.Raycast(position, Vector3.down, out RaycastHit hit, 20f, groundLayer))
        {
            return hit.point + Vector3.up * 1f; // Spawn 1m above ground
        }

        return position;
    }

    private GameObject GetWeightedRandomPrefab()
    {
        // Calculate total weight
        float totalWeight = 0f;
        foreach (var item in spawnableItems)
        {
            totalWeight += item.weight;
        }

        // Random value in range [0, totalWeight]
        float random = Random.Range(0f, totalWeight);

        // Find which item this falls into
        float currentWeight = 0f;
        foreach (var item in spawnableItems)
        {
            currentWeight += item.weight;
            if (random <= currentWeight)
            {
                return item.prefab;
            }
        }

        // Fallback (shouldn't reach here)
        return spawnableItems[0].prefab;
    }

    private void OnCollectibleExpired(PowerUp powerUp)
    {
        powerUp.OnExpired -= OnCollectibleExpired;

        // Return to pool
        GameObject prefab = GetOriginalPrefab(powerUp.gameObject);
        if (prefab != null && pools.TryGetValue(prefab, out var pool))
        {
            activeCollectibles.Remove(powerUp.transform);
            pool.Return(powerUp.transform);

            // Respawn if needed
            if (activeCollectibles.Count < spawnCount)
            {
                SpawnCollectibles(1);
            }
        }
    }

    private GameObject GetOriginalPrefab(GameObject instance)
    {
        // In real implementation, you might store a reference
        // For now, find by name matching
        string instanceName = instance.name.Replace("(Clone)", "").Trim();

        foreach (var item in spawnableItems)
        {
            if (item.prefab.name == instanceName)
            {
                return item.prefab;
            }
        }

        return null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}