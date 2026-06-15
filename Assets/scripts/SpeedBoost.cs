using UnityEngine;

public class SpeedBoost : MonoBehaviour
{
    [Header("Movement")]
    public float destroyZ = -15f;
    public float rotateSpeed = 120f;

    [Header("Boost Power")]
    public float boostSpeedAmount = 6f;
    public float boostDuration = 3f;

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (gameManager == null || gameManager.isGameOver || !gameManager.gameStarted) return;

        transform.Translate(Vector3.back * gameManager.gameSpeed * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);

        if (transform.position.z < destroyZ)
        {
            Destroy(gameObject);
        }
    }

    public float GetBoostSpeedAmount()
    {
        return boostSpeedAmount;
    }

    public float GetBoostDuration()
    {
        return boostDuration;
    }
}