using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void PlayNormalGame()
    {
        PlayerPrefs.SetInt("MissionMode", 0);
        PlayerPrefs.DeleteKey("MissionNumber");
        PlayerPrefs.DeleteKey("MissionDistanceTarget");
        PlayerPrefs.DeleteKey("MissionCoinTarget");
        PlayerPrefs.Save();

        SceneManager.LoadScene("GameScene");
    }

    public void OpenMissionScene()
    {
        SceneManager.LoadScene("Missions");
    }

    public void OpenCarSelect()
    {
        SceneManager.LoadScene("CarSelect");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Quit");
    }
}