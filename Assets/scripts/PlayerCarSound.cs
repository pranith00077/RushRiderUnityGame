using UnityEngine;

public class PlayerCarSound : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;
    public AudioSource engineAudioSource;

    [Header("Engine Sound")]
    public float minPitch = 0.8f;
    public float maxPitch = 1.8f;
    public float minVolume = 0.25f;
    public float maxVolume = 0.65f;

    [Header("Speed Range")]
    public float minSpeed = 8f;
    public float maxSpeed = 35f;

    void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }

        if (engineAudioSource == null)
        {
            engineAudioSource = GetComponent<AudioSource>();
        }

        if (engineAudioSource != null)
        {
            engineAudioSource.loop = true;
            engineAudioSource.playOnAwake = false;
            engineAudioSource.Stop();
        }
    }

    void Update()
    {
        if (gameManager == null || engineAudioSource == null) return;

        if (gameManager.isGameOver || !gameManager.gameStarted || Time.timeScale == 0f)
        {
            if (engineAudioSource.isPlaying)
            {
                engineAudioSource.Pause();
            }

            return;
        }

        if (!engineAudioSource.isPlaying)
        {
            engineAudioSource.Play();
        }

        float t = Mathf.InverseLerp(minSpeed, maxSpeed, gameManager.gameSpeed);

        engineAudioSource.pitch = Mathf.Lerp(minPitch, maxPitch, t);
        engineAudioSource.volume = Mathf.Lerp(minVolume, maxVolume, t);
    }
}