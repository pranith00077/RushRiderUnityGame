
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CarShopManager : MonoBehaviour
{
    [Header("Car Prices")]
    public int[] carPrices = { 0, 500, 1000, 2000 };

    [Header("Price Overlay Images")]
    public GameObject[] lockedPriceImages;

    [Header("Buy Buttons")]
    public GameObject[] buyButtons;

    [Header("Select Buttons")]
    public GameObject[] selectButtons;

    [Header("Selected Images")]
    public GameObject[] selectedImages;

    [Header("Price Texts")]
    public TextMeshProUGUI[] priceTexts;

    [Header("Gold Display")]
    public TextMeshProUGUI goldText;

    [Header("Error Message")]
    public TextMeshProUGUI errorText;
    public float errorDisplayTime = 2f;

    [Header("Scene")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Purchase Audio")]
    public AudioSource purchaseAudioSource;
    public AudioClip purchaseSound;

    private Coroutine errorCoroutine;

    void Start()
    {
        // Car 1 is always free and unlocked.
        PlayerPrefs.SetInt("CarUnlocked_0", 1);

        // Make sure a valid selected car exists.
        if (!PlayerPrefs.HasKey("SelectedCar"))
        {
            PlayerPrefs.SetInt("SelectedCar", 0);
        }

        PlayerPrefs.Save();

        if (errorText != null)
        {
            errorText.gameObject.SetActive(false);
        }

        UpdateShopUI();
    }

    public void BuyCar1()
    {
        BuyCar(0);
    }

    public void BuyCar2()
    {
        BuyCar(1);
    }

    public void BuyCar3()
    {
        BuyCar(2);
    }

    public void BuyCar4()
    {
        BuyCar(3);
    }

    public void SelectCar1()
    {
        SelectCar(0);
    }

    public void SelectCar2()
    {
        SelectCar(1);
    }

    public void SelectCar3()
    {
        SelectCar(2);
    }

    public void SelectCar4()
    {
        SelectCar(3);
    }

    void BuyCar(int carIndex)
    {
        if (!IsValidCar(carIndex))
        {
            return;
        }

        bool alreadyUnlocked =
            PlayerPrefs.GetInt(
                "CarUnlocked_" + carIndex,
                carIndex == 0 ? 1 : 0
            ) == 1;

        if (alreadyUnlocked)
        {
            UpdateShopUI();
            return;
        }

        int totalGold = PlayerPrefs.GetInt("TotalGold", 0);
        int carPrice = carPrices[carIndex];

        if (totalGold < carPrice)
        {
            ShowError("Gold not sufficient!");
            return;
        }

        totalGold -= carPrice;

        PlayerPrefs.SetInt("TotalGold", totalGold);
        PlayerPrefs.SetInt("CarUnlocked_" + carIndex, 1);
        PlayerPrefs.Save();

        // Purchase sound plays only after a successful purchase.
        if (purchaseAudioSource != null && purchaseSound != null)
        {
            purchaseAudioSource.PlayOneShot(purchaseSound);
        }

        UpdateShopUI();
    }

    void SelectCar(int carIndex)
    {
        if (!IsValidCar(carIndex))
        {
            return;
        }

        bool isUnlocked =
            PlayerPrefs.GetInt(
                "CarUnlocked_" + carIndex,
                carIndex == 0 ? 1 : 0
            ) == 1;

        if (!isUnlocked)
        {
            ShowError("Buy this car first!");
            return;
        }

        PlayerPrefs.SetInt("SelectedCar", carIndex);
        PlayerPrefs.Save();

        // Stay in the Car Selection scene.
        // Update all Select and Selected images immediately.
        UpdateShopUI();
    }

    void UpdateShopUI()
    {
        int totalGold = PlayerPrefs.GetInt("TotalGold", 0);
        int selectedCar = PlayerPrefs.GetInt("SelectedCar", 0);

        if (selectedCar < 0 || selectedCar >= carPrices.Length)
        {
            selectedCar = 0;
            PlayerPrefs.SetInt("SelectedCar", 0);
            PlayerPrefs.Save();
        }

        if (goldText != null)
        {
            goldText.text = totalGold.ToString();
        }

        for (int i = 0; i < carPrices.Length; i++)
        {
            bool isUnlocked =
                PlayerPrefs.GetInt(
                    "CarUnlocked_" + i,
                    i == 0 ? 1 : 0
                ) == 1;

            bool isSelected = isUnlocked && i == selectedCar;

            // Selected car:
            // Show only the Selected image.
            if (isSelected)
            {
                SetObjectActive(lockedPriceImages, i, false);
                SetObjectActive(buyButtons, i, false);
                SetObjectActive(selectButtons, i, false);
                SetObjectActive(selectedImages, i, true);
            }
            // Purchased but not selected:
            // Show only the Select button.
            else if (isUnlocked)
            {
                SetObjectActive(lockedPriceImages, i, false);
                SetObjectActive(buyButtons, i, false);
                SetObjectActive(selectButtons, i, true);
                SetObjectActive(selectedImages, i, false);
            }
            // Locked car:
            // Show price image and Buy button.
            else
            {
                SetObjectActive(lockedPriceImages, i, true);
                SetObjectActive(buyButtons, i, true);
                SetObjectActive(selectButtons, i, false);
                SetObjectActive(selectedImages, i, false);
            }

            if (priceTexts != null &&
                i < priceTexts.Length &&
                priceTexts[i] != null)
            {
                priceTexts[i].text =
                    carPrices[i] == 0
                    ? "FREE"
                    : carPrices[i].ToString();
            }
        }
    }

    void SetObjectActive(GameObject[] objects, int index, bool active)
    {
        if (objects != null &&
            index >= 0 &&
            index < objects.Length &&
            objects[index] != null)
        {
            objects[index].SetActive(active);
        }
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    void ShowError(string message)
    {
        if (errorText == null)
        {
            return;
        }

        if (errorCoroutine != null)
        {
            StopCoroutine(errorCoroutine);
        }

        errorCoroutine = StartCoroutine(
            ShowErrorCoroutine(message)
        );
    }

    IEnumerator ShowErrorCoroutine(string message)
    {
        errorText.text = message;
        errorText.gameObject.SetActive(true);

        yield return new WaitForSecondsRealtime(errorDisplayTime);

        errorText.gameObject.SetActive(false);
        errorCoroutine = null;
    }

    bool IsValidCar(int carIndex)
    {
        return carIndex >= 0 &&
               carIndex < carPrices.Length;
    }
}

