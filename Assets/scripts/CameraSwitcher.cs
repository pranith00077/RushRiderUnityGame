using UnityEngine;
using System.Collections;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Camera")]
    public Camera mainCamera;

    [Header("Camera Views")]
    public Transform thirdPersonView;
    public Transform topDownView;
    public Transform drivingSeatView;

    [Header("Smooth Follow")]
    public float moveSmooth = 8f;
    public float rotateSmooth = 8f;

    [Header("Camera Shake")]
    public float shakeDuration = 0.25f;
    public float shakeAmount = 0.25f;
    public float shakeReturnSmooth = 8f;

    private Transform currentView;
    private int cameraIndex = 0;
    private GameManager gameManager;

    private Vector3 shakeOffset = Vector3.zero;
    private Coroutine shakeCoroutine;

    void Start()
    {
        currentView = thirdPersonView;
        gameManager = FindObjectOfType<GameManager>();
    }

    void LateUpdate()
    {
        if (mainCamera == null || currentView == null) return;

        Vector3 targetPosition = currentView.position + shakeOffset;

        mainCamera.transform.position = Vector3.Lerp(
            mainCamera.transform.position,
            targetPosition,
            moveSmooth * Time.deltaTime
        );

        mainCamera.transform.rotation = Quaternion.Lerp(
            mainCamera.transform.rotation,
            currentView.rotation,
            rotateSmooth * Time.deltaTime
        );
    }

    public void SwitchCamera()
    {
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }

        if (gameManager == null || !gameManager.gameStarted || gameManager.isGameOver)
        {
            return;
        }

        cameraIndex++;

        if (cameraIndex > 2)
        {
            cameraIndex = 0;
        }

        if (cameraIndex == 0)
        {
            currentView = thirdPersonView;
        }
        else if (cameraIndex == 1)
        {
            currentView = topDownView;
        }
        else if (cameraIndex == 2)
        {
            currentView = drivingSeatView;
        }
    }

    public void ShakeCamera()
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }

        shakeCoroutine = StartCoroutine(ShakeRoutine());
    }

    IEnumerator ShakeRoutine()
    {
        float timer = 0f;

        while (timer < shakeDuration)
        {
            float x = Random.Range(-shakeAmount, shakeAmount);
            float y = Random.Range(-shakeAmount, shakeAmount);

            shakeOffset = new Vector3(x, y, 0f);

            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        while (shakeOffset.magnitude > 0.01f)
        {
            shakeOffset = Vector3.Lerp(
                shakeOffset,
                Vector3.zero,
                shakeReturnSmooth * Time.unscaledDeltaTime
            );

            yield return null;
        }

        shakeOffset = Vector3.zero;
    }
}