using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    [Header("Main Menu Music")]
    public AudioSource musicAudioSource;

    private const string MusicSettingKey = "MusicEnabled";

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LoadMusicSetting();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void LoadMusicSetting()
    {
        // Music is ON by default.
        bool musicEnabled =
            PlayerPrefs.GetInt(MusicSettingKey, 1) == 1;

        ApplyMusicSetting(musicEnabled);
    }

    public void ToggleMusic()
    {
        bool musicEnabled =
            PlayerPrefs.GetInt(MusicSettingKey, 1) == 1;

        musicEnabled = !musicEnabled;

        PlayerPrefs.SetInt(
            MusicSettingKey,
            musicEnabled ? 1 : 0
        );

        PlayerPrefs.Save();

        ApplyMusicSetting(musicEnabled);
    }

    public void TurnMusicOn()
    {
        PlayerPrefs.SetInt(MusicSettingKey, 1);
        PlayerPrefs.Save();

        ApplyMusicSetting(true);
    }

    public void TurnMusicOff()
    {
        PlayerPrefs.SetInt(MusicSettingKey, 0);
        PlayerPrefs.Save();

        ApplyMusicSetting(false);
    }

    public bool IsMusicEnabled()
    {
        return PlayerPrefs.GetInt(MusicSettingKey, 1) == 1;
    }

    void ApplyMusicSetting(bool musicEnabled)
    {
        if (musicAudioSource == null)
        {
            return;
        }

        if (musicEnabled)
        {
            musicAudioSource.mute = false;

            if (!musicAudioSource.isPlaying)
            {
                musicAudioSource.Play();
            }
        }
        else
        {
            musicAudioSource.mute = true;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Stop menu music inside the gameplay scene.
        if (scene.name == "GameScene")
        {
            if (musicAudioSource != null)
            {
                musicAudioSource.Stop();
            }
        }
        else
        {
            LoadMusicSetting();
        }
    }
}