using TMPro;
using UnityEngine;

public class GoldDisplay : MonoBehaviour
{
    public TextMeshProUGUI goldText;
    public string goldLabel = "";

    void Start()
    {
        UpdateGoldDisplay();
    }

    void OnEnable()
    {
        UpdateGoldDisplay();
    }

    public void UpdateGoldDisplay()
    {
        int totalGold = PlayerPrefs.GetInt("TotalGold", 0);

        if (goldText != null)
        {
            goldText.text = goldLabel + totalGold;
        }
    }
}