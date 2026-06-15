using UnityEngine;
using System.Collections;

public class PlayerCollision : MonoBehaviour
{
    [Header("Respawn Settings")]
    public Vector3 respawnPosition = new Vector3(0f, 0.4f, -8f);
    public float invincibleTime = 2f;
    public float blinkSpeed = 0.15f;

    private bool isInvincible = false;
    private Renderer[] carRenderers;
    private Collider playerCollider;

    [Header("Blink Objects")]
    public Transform carModelHolder;
    public GameObject[] boostExhaustEffects;

    [Header("Crash Audio")]
    public AudioSource crashAudioSource;
    public AudioClip crashSound;

    [Header("Coin Audio")]
    public AudioSource coinAudioSource;
    public AudioClip coinSound;

    void Start()
    {
        carRenderers = GetComponentsInChildren<Renderer>();
        playerCollider = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        GameManager gameManager = FindObjectOfType<GameManager>();

        if (gameManager == null) return;

        if (other.CompareTag("Traffic"))
        {
            if (isInvincible) return;

            if (crashAudioSource != null && crashSound != null)
            {
                crashAudioSource.PlayOneShot(crashSound);
            }

            bool isDead = gameManager.TakeDamage(1);
            gameManager.StopBoostImmediately();
            Destroy(other.gameObject);

            CameraSwitcher cameraSwitcher = FindObjectOfType<CameraSwitcher>();

            if (cameraSwitcher != null)
            {
                cameraSwitcher.ShakeCamera();
            }

            if (isDead)
            {
                isInvincible = true;
                StartCoroutine(GameOverAfterCrashDelay(gameManager));
            }
            else
            {
                gameManager.ResetSpeedAfterCrash();
                StartCoroutine(RespawnWithBlink());
            }
        }

        if (other.CompareTag("Boost"))
        {
            SpeedBoost boost = other.GetComponent<SpeedBoost>();

            if (boost != null)
            {
                gameManager.ActivateBoost(
                    boost.GetBoostSpeedAmount(),
                    boost.GetBoostDuration()
                );
            }

            Destroy(other.gameObject);
        }

        if (other.CompareTag("Coin"))
        {
            if (coinAudioSource != null && coinSound != null)
            {
                coinAudioSource.PlayOneShot(coinSound);
            }

            Coin coin = other.GetComponent<Coin>();

            if (coin != null)
            {
                gameManager.AddCoin(coin.coinValue);
            }

            Destroy(other.gameObject);
        }
    }

    IEnumerator RespawnWithBlink()
    {
        isInvincible = true;

        transform.position = respawnPosition;
        transform.rotation = Quaternion.identity;

        float timer = 0f;

        while (timer < invincibleTime)
        {
            SetCarVisible(false);
            yield return new WaitForSeconds(blinkSpeed);

            SetCarVisible(true);
            yield return new WaitForSeconds(blinkSpeed);

            timer += blinkSpeed * 2f;
        }

        SetCarVisible(true);
        isInvincible = false;
    }

    void SetCarVisible(bool visible)
    {
        foreach (Renderer rend in carRenderers)
        {
            if (rend != null)
            {
                rend.enabled = visible;
            }
        }

        SetBoostVisible(visible);
    }

    void SetBoostVisible(bool visible)
    {
        for (int i = 0; i < boostExhaustEffects.Length; i++)
        {
            if (boostExhaustEffects[i] != null && boostExhaustEffects[i].activeSelf)
            {
                Renderer[] boostRenderers = boostExhaustEffects[i].GetComponentsInChildren<Renderer>(true);

                foreach (Renderer rend in boostRenderers)
                {
                    if (rend != null)
                    {
                        rend.enabled = visible;
                    }
                }
            }
        }
    }

    IEnumerator GameOverAfterCrashDelay(GameManager gameManager)
    {
        yield return new WaitForSecondsRealtime(0.1f);

        gameManager.GameOver();
    }
}