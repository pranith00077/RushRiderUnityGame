
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public bool isGameOver = false;

    [Header("Speed Settings")]
    public float gameSpeed = 8f;
    public float maxSpeed = 22f;
    public float speedIncreaseRate = 0.2f;
    public float boostSlowDownTime = 2f;
    private float startSpeed;

    [Header("Distance Settings")]
    public float distanceCovered = 0f;

    private float savedBestDistance = 0f;

    [Header("UI")]
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI distanceText;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalDistanceText;
    public GameObject boostText;
    public TextMeshProUGUI bestDistanceText;

    [Header("Pause UI")]
    public GameObject pausePanel;
    public GameObject pauseButton;
    private bool isPaused = false;

    private float normalSpeed;
    private bool isBoosting = false;

    [Header("Settings UI")]
    public GameObject settingsPanel;
    public GameObject leftButton;
    public GameObject rightButton;
    public GameObject steeringWheel;
    public PlayerCarController playerController;

    [Header("Coin Settings")]
    public int coins = 0;
    public TextMeshProUGUI coinText;

    [Header("Countdown UI")]
    public TextMeshProUGUI countdownText;
    public bool gameStarted = false;

    [Header("Health Settings")]
    public int maxHealth = 3;
    public int currentHealth;
    public TextMeshProUGUI healthText;

    [Header("Mission Settings")]
    public int missionNumber;
    public float missionDistanceTarget;
    public int missionCoinTarget;
    public TextMeshProUGUI missionText;
    public GameObject missionCompletePanel;
    public GameObject missionTextBackground;

    [Header("UI Text Labels")]
    public string speedLabel = "Speed: ";
    public string distanceLabel = "Distance: ";
    public string coinLabel = "Coins: ";
    public string healthLabel = "";

    [Header("Gameplay Buttons")]
    public GameObject controlsGroup;

    [Header("Boost Exhaust FX")]
    public CarBoostFireFX carBoostFireFX;
    private Coroutine boostCoroutine;

    [Header("Countdown Audio")]
    public AudioSource countdownAudioSource;
    public AudioClip countdownSound;
    public AudioClip goSound;

    [Header("Best Distance Audio")]
    public AudioSource bestDistanceAudioSource;
    public AudioClip bestDistanceSound;
    private bool bestDistanceSoundPlayed = false;

    [Header("MiniMap UI")]
    public GameObject miniMapCameraObject;
    public GameObject miniMapFrame;

    [Header("Mission Complete Audio")]
    public AudioSource missionCompleteAudioSource;
    public AudioClip missionCompleteSound;

    void Start()
    {
        savedBestDistance = PlayerPrefs.GetFloat("BestDistance", 0f);

        Time.timeScale = 0f;
        normalSpeed = gameSpeed;
        startSpeed = gameSpeed;
        gameStarted = false;

        SetMiniMapVisible(false);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
        }

        LoadControlMode();

        currentHealth = maxHealth;
        UpdateUI();

        StartCoroutine(StartCountdown());
        LoadMission();
    }

    void Update()
    {
        if (isGameOver || !gameStarted)
        {
            return;
        }

        if (!isBoosting && gameSpeed < maxSpeed)
        {
            gameSpeed += speedIncreaseRate * Time.deltaTime;
            normalSpeed = gameSpeed;
        }

        float speedKmh = gameSpeed * 10f;
        float speedMetersPerSecond = speedKmh / 3.6f;

        distanceCovered += speedMetersPerSecond * Time.deltaTime;

        if (!bestDistanceSoundPlayed &&
            savedBestDistance > 0f &&
            distanceCovered > savedBestDistance)
        {
            bestDistanceSoundPlayed = true;

            if (bestDistanceAudioSource != null &&
                bestDistanceSound != null)
            {
                bestDistanceAudioSource.PlayOneShot(
                    bestDistanceSound
                );
            }
        }

        UpdateUI();
        CheckMissionComplete();
    }

    void UpdateUI()
    {
        if (speedText != null)
        {
            speedText.text =
                " " + Mathf.RoundToInt(gameSpeed * 10f) + " km/h";
        }

        if (distanceText != null)
        {
            distanceText.text =
                "Travel: " +
                Mathf.RoundToInt(distanceCovered) +
                " m";
        }

        if (coinText != null)
        {
            coinText.text = " " + coins;
        }

        if (healthText != null)
        {
            healthText.text = " " + currentHealth;
        }
    }

    public void ActivateBoost(float boostAmount, float duration)
    {
        if (isGameOver)
        {
            return;
        }

        if (boostCoroutine != null)
        {
            StopCoroutine(boostCoroutine);
        }

        boostCoroutine =
            StartCoroutine(BoostRoutine(boostAmount, duration));
    }

    private System.Collections.IEnumerator BoostRoutine(
        float boostAmount,
        float duration
    )
    {
        isBoosting = true;

        if (boostText != null)
        {
            boostText.gameObject.SetActive(true);
        }

        if (carBoostFireFX != null)
        {
            carBoostFireFX.StartFire();
        }

        gameSpeed = normalSpeed + boostAmount;

        yield return new WaitForSeconds(duration);

        if (boostText != null)
        {
            boostText.gameObject.SetActive(false);
        }

        if (carBoostFireFX != null)
        {
            carBoostFireFX.StopFire();
        }

        float timer = 0f;
        float boostedSpeed = gameSpeed;

        while (timer < boostSlowDownTime)
        {
            timer += Time.deltaTime;

            gameSpeed = Mathf.Lerp(
                boostedSpeed,
                normalSpeed,
                timer / boostSlowDownTime
            );

            yield return null;
        }

        gameSpeed = normalSpeed;
        isBoosting = false;
        boostCoroutine = null;
    }

    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;

        SetMiniMapVisible(false);

        if (controlsGroup != null)
        {
            controlsGroup.SetActive(false);
        }

        if (distanceCovered > savedBestDistance)
        {
            savedBestDistance = distanceCovered;

            PlayerPrefs.SetFloat(
                "BestDistance",
                savedBestDistance
            );

            PlayerPrefs.Save();
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (finalDistanceText != null)
        {
            finalDistanceText.text =
                "Travel: " + FormatDistance(distanceCovered);
        }

        if (bestDistanceText != null)
        {
            bestDistanceText.text =
                "Best: " + FormatDistance(savedBestDistance);
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void PauseGame()
    {
        if (isGameOver || !gameStarted)
        {
            return;
        }

        isPaused = true;

        SetMiniMapVisible(false);

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }

        if (controlsGroup != null)
        {
            controlsGroup.SetActive(false);
        }

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (isGameOver)
        {
            return;
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (pauseButton != null)
        {
            pauseButton.SetActive(false);
        }

        isPaused = false;

        StartCoroutine(StartCountdown());
    }

    public void QuitGame()
    {
        SaveBestDistance();
        SaveCurrentProgress();

        Application.Quit();
    }

    public void OpenSettings()
    {
        SetMiniMapVisible(false);

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    public void CloseSettings()
    {
        SetMiniMapVisible(false);

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }

    public void SelectButtonControls()
    {
        PlayerPrefs.SetInt("ControlMode", 0);
        PlayerPrefs.Save();

        if (playerController != null)
        {
            playerController.UseButtonControls();
        }

        if (leftButton != null)
        {
            leftButton.SetActive(true);
        }

        if (rightButton != null)
        {
            rightButton.SetActive(true);
        }

        if (steeringWheel != null)
        {
            steeringWheel.SetActive(false);
        }

        if (pauseButton != null &&
            gameStarted &&
            !isGameOver)
        {
            pauseButton.SetActive(true);
        }
    }

    public void SelectSteeringWheelControls()
    {
        PlayerPrefs.SetInt("ControlMode", 1);
        PlayerPrefs.Save();

        if (playerController != null)
        {
            playerController.UseSteeringWheelControls();
        }

        if (leftButton != null)
        {
            leftButton.SetActive(false);
        }

        if (rightButton != null)
        {
            rightButton.SetActive(false);
        }

        if (steeringWheel != null)
        {
            steeringWheel.SetActive(true);
        }

        if (pauseButton != null &&
            gameStarted &&
            !isGameOver)
        {
            pauseButton.SetActive(true);
        }
    }

    void LoadControlMode()
    {
        int controlMode =
            PlayerPrefs.GetInt("ControlMode", 0);

        if (controlMode == 1)
        {
            SelectSteeringWheelControls();
        }
        else
        {
            SelectButtonControls();
        }

        if (pauseButton != null &&
            gameStarted &&
            !isGameOver)
        {
            pauseButton.SetActive(true);
        }
    }

    public void AddCoin(int amount)
    {
        coins += amount;

        int totalGold =
            PlayerPrefs.GetInt("TotalGold", 0);

        totalGold += amount;

        PlayerPrefs.SetInt("TotalGold", totalGold);
        PlayerPrefs.Save();

        UpdateUI();
    }

    string FormatDistance(float distance)
    {
        if (distance < 1000f)
        {
            return Mathf.RoundToInt(distance) + " m";
        }

        return (distance / 1000f).ToString("F2") + " km";
    }

    private System.Collections.IEnumerator StartCountdown()
    {
        gameStarted = false;
        Time.timeScale = 0f;

        SetMiniMapVisible(false);

        if (controlsGroup != null)
        {
            controlsGroup.SetActive(false);
        }

        int missionMode =
            PlayerPrefs.GetInt("MissionMode", 0);

        if (missionMode == 1)
        {
            LoadMission();

            if (missionTextBackground != null)
            {
                missionTextBackground.SetActive(true);
                missionTextBackground.transform.SetAsLastSibling();
            }

            if (missionText != null)
            {
                missionText.gameObject.SetActive(true);
                missionText.transform.SetAsLastSibling();
            }
        }
        else
        {
            if (missionText != null)
            {
                missionText.gameObject.SetActive(false);
            }

            if (missionTextBackground != null)
            {
                missionTextBackground.SetActive(false);
            }
        }

        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(true);
            countdownText.transform.SetAsLastSibling();

            countdownText.text = "Game starts in";

            yield return new WaitForSecondsRealtime(1f);

            countdownText.text = "3";

            if (countdownAudioSource != null &&
                countdownSound != null)
            {
                countdownAudioSource.clip = countdownSound;
                countdownAudioSource.Play();
            }

            yield return new WaitForSecondsRealtime(1f);

            countdownText.text = "2";

            yield return new WaitForSecondsRealtime(1f);

            countdownText.text = "1";

            yield return new WaitForSecondsRealtime(1f);

            if (countdownAudioSource != null)
            {
                countdownAudioSource.Stop();
            }

            countdownText.text = "GO!";

            if (countdownAudioSource != null &&
                goSound != null)
            {
                countdownAudioSource.PlayOneShot(goSound, 3f);
            }

            yield return new WaitForSecondsRealtime(0.7f);

            countdownText.gameObject.SetActive(false);
        }

        yield return new WaitForSecondsRealtime(0.3f);

        if (missionText != null)
        {
            missionText.gameObject.SetActive(false);
        }

        if (missionTextBackground != null)
        {
            missionTextBackground.SetActive(false);
        }

        if (controlsGroup != null)
        {
            controlsGroup.SetActive(true);
            LoadControlMode();
        }

        gameStarted = true;

        SetMiniMapVisible(true);

        if (pauseButton != null && !isGameOver)
        {
            pauseButton.SetActive(true);
        }

        Time.timeScale = 1f;
    }

    public bool TakeDamage(int damageAmount)
    {
        if (isGameOver)
        {
            return false;
        }

        currentHealth -= damageAmount;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateUI();

        return currentHealth <= 0;
    }

    public void ResetSpeedAfterCrash()
    {
        gameSpeed = startSpeed;
        normalSpeed = startSpeed;

        if (boostText != null)
        {
            boostText.SetActive(false);
        }

        isBoosting = false;
    }

    void LoadMission()
    {
        missionNumber =
            PlayerPrefs.GetInt("MissionNumber", 1);

        missionDistanceTarget =
            PlayerPrefs.GetFloat(
                "MissionDistanceTarget",
                500f
            );

        missionCoinTarget =
            PlayerPrefs.GetInt("MissionCoinTarget", 0);

        if (missionText != null)
        {
            if (missionCoinTarget > 0)
            {
                missionText.text =
                    missionNumber +
                    ": Reach " +
                    Mathf.RoundToInt(missionDistanceTarget) +
                    " m + Collect " +
                    missionCoinTarget +
                    " Coins";
            }
            else
            {
                missionText.text =
                    missionNumber +
                    ": Reach " +
                    Mathf.RoundToInt(missionDistanceTarget) +
                    " m";
            }
        }
    }

    void CheckMissionComplete()
    {
        if (isGameOver)
        {
            return;
        }

        int missionMode =
            PlayerPrefs.GetInt("MissionMode", 0);

        if (missionMode == 0)
        {
            return;
        }

        bool distanceDone =
            distanceCovered >= missionDistanceTarget;

        bool coinsDone =
            coins >= missionCoinTarget;

        if (distanceDone && coinsDone)
        {
            MissionComplete();
        }
    }

    void MissionComplete()
    {
        isGameOver = true;

        SetMiniMapVisible(false);

        if (controlsGroup != null)
        {
            controlsGroup.SetActive(false);
        }

        PlayerPrefs.SetInt(
            "MissionCompleted_" + missionNumber,
            1
        );

        PlayerPrefs.Save();

        if (missionCompletePanel != null)
        {
            missionCompletePanel.SetActive(true);
        }

        if (missionCompleteAudioSource != null &&
            missionCompleteSound != null)
        {
            missionCompleteAudioSource.PlayOneShot(
                missionCompleteSound
            );
        }

        Time.timeScale = 0f;
    }

    public void QuitToMainMenu()
    {
        SaveBestDistance();
        SaveCurrentProgress();

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void OpenMissionScene()
    {
        SceneManager.LoadScene("Missions");
    }

    public void SelectButtonControlsAndStart()
    {
        SelectButtonControls();

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (pauseButton != null)
        {
            pauseButton.SetActive(false);
        }

        isPaused = false;

        StartCoroutine(StartCountdown());
    }

    public void SelectSteeringControlsAndStart()
    {
        SelectSteeringWheelControls();

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (pauseButton != null)
        {
            pauseButton.SetActive(false);
        }

        isPaused = false;

        StartCoroutine(StartCountdown());
    }

    public void StopBoostImmediately()
    {
        if (boostCoroutine != null)
        {
            StopCoroutine(boostCoroutine);
            boostCoroutine = null;
        }

        isBoosting = false;

        gameSpeed = startSpeed;
        normalSpeed = startSpeed;

        if (boostText != null)
        {
            boostText.gameObject.SetActive(false);
        }

        if (carBoostFireFX != null)
        {
            carBoostFireFX.StopFire();
        }
    }

    void SetMiniMapVisible(bool visible)
    {
        if (miniMapCameraObject != null)
        {
            miniMapCameraObject.SetActive(visible);
        }

        if (miniMapFrame != null)
        {
            miniMapFrame.SetActive(visible);
        }
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveBestDistance();
            SaveCurrentProgress();
        }
    }

    void OnApplicationQuit()
    {
        SaveBestDistance();
        SaveCurrentProgress();
    }

    void SaveBestDistance()
    {
        if (distanceCovered > savedBestDistance)
        {
            savedBestDistance = distanceCovered;
        }

        PlayerPrefs.SetFloat(
            "BestDistance",
            savedBestDistance
        );

        PlayerPrefs.Save();
    }

    void SaveCurrentProgress()
    {
        PlayerPrefs.SetInt(
            "TotalGold",
            PlayerPrefs.GetInt("TotalGold", 0)
        );

        PlayerPrefs.SetFloat(
            "BestDistance",
            PlayerPrefs.GetFloat(
                "BestDistance",
                savedBestDistance
            )
        );

        PlayerPrefs.SetInt(
            "SelectedCar",
            PlayerPrefs.GetInt("SelectedCar", 0)
        );

        PlayerPrefs.Save();
    }
}

