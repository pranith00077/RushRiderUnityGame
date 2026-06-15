using UnityEngine;
using UnityEngine.UI;

public class MissionButtonImageStatus : MonoBehaviour
{
    [Header("Mission")]
    public int missionNumber;

    [Header("Button Image")]
    public Image missionButtonImage;

    [Header("Sprites")]
    public Sprite normalMissionSprite;
    public Sprite completedSprite;

    void Start()
    {
        UpdateMissionImage();
    }

    void OnEnable()
    {
        UpdateMissionImage();
    }

    void UpdateMissionImage()
    {
        bool isCompleted =
            PlayerPrefs.GetInt("MissionCompleted_" + missionNumber, 0) == 1;

        if (missionButtonImage == null)
        {
            return;
        }

        missionButtonImage.sprite =
            isCompleted ? completedSprite : normalMissionSprite;
    }
}