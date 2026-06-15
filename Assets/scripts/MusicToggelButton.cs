using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MusicToggleButton : MonoBehaviour
{
    [Header("Optional Text")]
    public TextMeshProUGUI buttonText;

    [Header("Optional Images")]
    public Image buttonImage;
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;

    void Start()
    {
        UpdateButtonAppearance();
    }

    void OnEnable()
    {
        UpdateButtonAppearance();
    }

    public void ToggleMusic()
    {
        if (MusicManager.instance == null)
        {
            return;
        }

        MusicManager.instance.ToggleMusic();
        UpdateButtonAppearance();
    }

    void UpdateButtonAppearance()
    {
        bool musicEnabled =
            PlayerPrefs.GetInt("MusicEnabled", 1) == 1;

        if (buttonText != null)
        {
            buttonText.text =
                musicEnabled ? "" : "";
        }

        if (buttonImage != null)
        {
            buttonImage.sprite =
                musicEnabled ? musicOnSprite : musicOffSprite;
        }
    }
}