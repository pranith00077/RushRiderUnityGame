using UnityEngine;

public class PlayerCarVisualManager : MonoBehaviour
{
    public GameObject[] carModels;

    void Start()
    {
        ShowSelectedCar();
    }

    void ShowSelectedCar()
    {
        int selectedCar = PlayerPrefs.GetInt("SelectedCar", 0);

        if (selectedCar < 0 || selectedCar >= carModels.Length)
        {
            selectedCar = 0;
        }

        for (int i = 0; i < carModels.Length; i++)
        {
            if (carModels[i] != null)
            {
                carModels[i].SetActive(i == selectedCar);
            }
        }
    }
}