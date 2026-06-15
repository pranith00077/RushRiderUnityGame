using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SplashScreenManager : MonoBehaviour
{
    public float splashTime = 2f;
    public string nextSceneName = "MainMenu";

    void Start()
    {
        StartCoroutine(LoadMainMenu());
    }

    IEnumerator LoadMainMenu()
    {
        yield return new WaitForSeconds(splashTime);
        SceneManager.LoadScene(nextSceneName);
    }
}