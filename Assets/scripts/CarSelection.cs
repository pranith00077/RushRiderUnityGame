using UnityEngine;
using UnityEngine.SceneManagement;

public class CarSelectManager : MonoBehaviour
{
    public void SelectCar1()
    {
        PlayerPrefs.SetInt("SelectedCar", 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainMenu");
    }

    public void SelectCar2()
    {
        PlayerPrefs.SetInt("SelectedCar", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainMenu");
    }

    public void SelectCar3()
    {
        PlayerPrefs.SetInt("SelectedCar", 2);
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainMenu");
    }

    public void SelectCar4()
    {
        PlayerPrefs.SetInt("SelectedCar", 3);
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainMenu");
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}