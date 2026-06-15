using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerCarController : MonoBehaviour
{
    [Header("Car Movement")]
    public float steeringSpeed = 5f;
    public float maxX = 2.1f;

    [Header("Car Feel")]
    public float smoothSteer = 8f;
    public float tiltAmount = 12f;
    public float rotationSmooth = 8f;

    [Header("Steering Wheel")]
    public bool useSteeringWheel = false;
    public RectTransform steeringWheel;
    public float wheelSensitivity = 1f;

    [Header("Tilt Control")]
    public bool useTiltControl = false;
    public float tiltSensitivity = 2.5f;
    public float tiltDeadZone = 0.08f;

    private float steerInput;
    private float currentSteer;
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (gameManager == null || gameManager.isGameOver || !gameManager.gameStarted)
        {
            return;
        }

        if (useSteeringWheel)
        {
            HandleSteeringWheel();
        }

        if (useTiltControl)
        {
            HandleTiltControl();
        }

        currentSteer = Mathf.Lerp(currentSteer, steerInput, smoothSteer * Time.deltaTime);

        float newX = transform.position.x + currentSteer * steeringSpeed * Time.deltaTime;
        newX = Mathf.Clamp(newX, -maxX, maxX);

        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        float targetZRotation = -currentSteer * tiltAmount;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetZRotation);

        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSmooth * Time.deltaTime);
    }

    void HandleSteeringWheel()
    {
        if (Input.GetMouseButton(0))
        {
            Vector2 mousePos = Input.mousePosition;

            if (steeringWheel != null)
            {
                Vector2 wheelCenter = RectTransformUtility.WorldToScreenPoint(null, steeringWheel.position);
                float differenceX = mousePos.x - wheelCenter.x;

                steerInput = Mathf.Clamp(differenceX / 150f, -1f, 1f) * wheelSensitivity;

                float wheelRotation = -steerInput * 90f;
                steeringWheel.localRotation = Quaternion.Euler(0f, 0f, wheelRotation);
            }
        }
        else
        {
            steerInput = 0f;

            if (steeringWheel != null)
            {
                steeringWheel.localRotation = Quaternion.Lerp(
                    steeringWheel.localRotation,
                    Quaternion.identity,
                    8f * Time.deltaTime
                );
            }
        }
    }

    void HandleTiltControl()
    {
        float tiltInput = Input.acceleration.x;

        if (Mathf.Abs(tiltInput) < tiltDeadZone)
        {
            steerInput = 0f;
        }
        else
        {
            steerInput = Mathf.Clamp(tiltInput * tiltSensitivity, -1f, 1f);
        }
    }

    public void SteerLeftDown()
    {
        if (!useSteeringWheel && !useTiltControl)
        {
            steerInput = -1f;
        }
    }

    public void SteerRightDown()
    {
        if (!useSteeringWheel && !useTiltControl)
        {
            steerInput = 1f;
        }
    }

    public void StopSteering()
    {
        if (!useSteeringWheel && !useTiltControl)
        {
            steerInput = 0f;
        }
    }

    public void UseButtonControls()
    {
        useSteeringWheel = false;
        useTiltControl = false;
        steerInput = 0f;

        if (steeringWheel != null)
        {
            steeringWheel.localRotation = Quaternion.identity;
        }
    }

    public void UseSteeringWheelControls()
    {
        useSteeringWheel = true;
        useTiltControl = false;
        steerInput = 0f;
    }

    public void UseTiltControls()
    {
        useSteeringWheel = false;
        useTiltControl = true;
        steerInput = 0f;

        if (steeringWheel != null)
        {
            steeringWheel.localRotation = Quaternion.identity;
        }
    }

    public float GetCurrentSteer()
    {
        return currentSteer;
    }
}