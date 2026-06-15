using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionManager : MonoBehaviour
{
    public void StartMission1()
    {
        PlayerPrefs.SetInt("MissionMode", 1);
        PlayerPrefs.SetInt("MissionNumber", 1);
        PlayerPrefs.SetFloat("MissionDistanceTarget", 10000f);
        PlayerPrefs.SetInt("MissionCoinTarget", 0);
        PlayerPrefs.Save();

        SceneManager.LoadScene("GameScene");
    }

    public void StartMission2()
    {
        PlayerPrefs.SetInt("MissionMode", 1);
        PlayerPrefs.SetInt("MissionNumber", 2);
        PlayerPrefs.SetFloat("MissionDistanceTarget", 15000f);
        PlayerPrefs.SetInt("MissionCoinTarget", 200);
        PlayerPrefs.Save();

        SceneManager.LoadScene("GameScene");
    }

    public void StartMission3()
    {
        PlayerPrefs.SetInt("MissionMode", 1);
        PlayerPrefs.SetInt("MissionNumber", 3);
        PlayerPrefs.SetFloat("MissionDistanceTarget", 20000f);
        PlayerPrefs.SetInt("MissionCoinTarget", 500);
        PlayerPrefs.Save();

        SceneManager.LoadScene("GameScene");
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}