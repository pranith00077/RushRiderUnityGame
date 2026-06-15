using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Coin Settings")]
    public int coinValue = 10;
    public float destroyZ = -15f;
    public float rotateSpeed = 180f;

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (gameManager == null || gameManager.isGameOver || !gameManager.gameStarted) return;

        // Move coin from front side toward player
        transform.position += Vector3.back * gameManager.gameSpeed * Time.deltaTime;

        // Rotate coin visually
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);

        if (transform.position.z < destroyZ)
        {
            Destroy(gameObject);
        }
    }
}