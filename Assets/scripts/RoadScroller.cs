using UnityEngine;

public class RoadScroller : MonoBehaviour
{
    public float roadLength = 50f;
    public int totalRoadPieces = 3;

    [Header("Road Speed Feel")]
    public float roadSpeedMultiplier = 1.3f;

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

        float speed = gameManager.gameSpeed * roadSpeedMultiplier;

        transform.Translate(Vector3.back * speed * Time.deltaTime, Space.World);

        if (transform.position.z <= -roadLength)
        {
            transform.position += new Vector3(0f, 0f, roadLength * totalRoadPieces);
        }
    }
}