using UnityEngine;

public class BoostSpawner : MonoBehaviour
{
    public GameObject boostPrefab;

    public float spawnInterval = 5f;
    public float spawnZ = 18f;
    public float boostY = 0.5f;
    public float spawnRangeX = 2.1f;

    private float timer;
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (gameManager != null && gameManager.isGameOver || !gameManager.gameStarted) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnBoost();
            timer = 0f;
        }
    }

    void SpawnBoost()
    {
        if (boostPrefab == null)
        {
            Debug.LogError("Boost Prefab is not assigned in BoostSpawner!");
            return;
        }

        float randomX = Random.Range(-spawnRangeX, spawnRangeX);

        Vector3 spawnPosition = new Vector3(randomX, boostY, spawnZ);

        Instantiate(boostPrefab, spawnPosition, Quaternion.identity);

        Debug.Log("Speed boost spawned");
    }
}