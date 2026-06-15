using UnityEngine;

public class TrafficCar : MonoBehaviour
{
    [Header("Traffic Movement")]
    public float destroyZ = -25f;

    [Tooltip("Extra speed added to traffic so it feels like the vehicle is really moving.")]
    public float trafficExtraSpeed = 6f;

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

        float moveSpeed = gameManager.gameSpeed + trafficExtraSpeed;

        transform.position += Vector3.back * moveSpeed * Time.deltaTime;

        if (transform.position.z < destroyZ)
        {
            Destroy(gameObject);
        }
    }
}