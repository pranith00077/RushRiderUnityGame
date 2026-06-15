using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Coin")]
    public GameObject coinPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 2f;
    public float spawnZ = 70f;
    public float spawnY = 0.8f;
    public float spawnRangeX = 2.5f;

    [Header("Coin Row")]
    [Range(0f, 1f)]
    public float rowSpawnChance = 0.35f;

    public int coinsInRow = 6;
    public float coinSpacing = 2f;

    private float spawnTimer;

    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnCoins();
        }
    }

    void SpawnCoins()
    {
        float spawnX = Random.Range(-spawnRangeX, spawnRangeX);

        bool spawnRow = Random.value <= rowSpawnChance;

        if (spawnRow)
        {
            SpawnCoinRow(spawnX);
        }
        else
        {
            SpawnSingleCoin(spawnX);
        }
    }

    void SpawnSingleCoin(float spawnX)
    {
        Vector3 spawnPosition = new Vector3(
            spawnX,
            spawnY,
            spawnZ
        );

        Instantiate(
            coinPrefab,
            spawnPosition,
            coinPrefab.transform.rotation
        );
    }

    void SpawnCoinRow(float spawnX)
    {
        for (int i = 0; i < coinsInRow; i++)
        {
            Vector3 spawnPosition = new Vector3(
                spawnX,
                spawnY,
                spawnZ + i * coinSpacing
            );

            Instantiate(
                coinPrefab,
                spawnPosition,
                coinPrefab.transform.rotation
            );
        }
    }
}