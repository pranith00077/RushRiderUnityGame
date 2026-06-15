using UnityEngine;

public class TrafficSpawner : MonoBehaviour
{
    [Header("Traffic Prefabs")]
    public GameObject[] trafficPrefabs;

    [Header("Spawn Settings")]
    public float spawnInterval = 1.6f;
    public float minSpawnInterval = 0.8f;
    public float spawnZ = 24f;
    public float trafficY = 0.4f;

    [Header("Road X Range")]
    public float spawnRangeX = 1.6f;

    private float timer;
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (gameManager == null || gameManager.isGameOver || !gameManager.gameStarted)
        {
            return;
        }

        timer += Time.deltaTime;

        float currentInterval = Mathf.Lerp(
            spawnInterval,
            minSpawnInterval,
            gameManager.gameSpeed / gameManager.maxSpeed
        );

        if (timer >= currentInterval)
        {
            SpawnTraffic();
            timer = 0f;
        }
    }

    void SpawnTraffic()
    {
        if (trafficPrefabs == null || trafficPrefabs.Length == 0)
        {
            Debug.LogError("No traffic prefabs assigned!");
            return;
        }

        int randomIndex = Random.Range(0, trafficPrefabs.Length);
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);

        Vector3 spawnPosition = new Vector3(randomX, trafficY, spawnZ);

        Instantiate(
            trafficPrefabs[randomIndex],
            spawnPosition,
            Quaternion.identity
        );
    }
}