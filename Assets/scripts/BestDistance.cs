using TMPro;
using UnityEngine;

public class MainMenuBestDistance : MonoBehaviour
{
    [Header("Best Distance UI")]
    public TextMeshProUGUI bestDistanceText;

    void Start()
    {
        ShowBestDistance();
    }

    void OnEnable()
    {
        ShowBestDistance();
    }

    void ShowBestDistance()
    {
        float bestDistance = PlayerPrefs.GetFloat("BestDistance", 0f);

        if (bestDistanceText != null)
        {
            bestDistanceText.text =
                "Best: " + FormatDistance(bestDistance);
        }
    }

    string FormatDistance(float distance)
    {
        if (distance < 1000f)
        {
            return Mathf.RoundToInt(distance) + " m";
        }

        return (distance / 1000f).ToString("F2") + " km";
    }
}