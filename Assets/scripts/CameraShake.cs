using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public float shakeDuration = 0.25f;
    public float shakeAmount = 0.25f;
    public float returnSmoothSpeed = 8f;

    private Vector3 originalLocalPosition;
    private Coroutine shakeCoroutine;

    void Start()
    {
        originalLocalPosition = transform.localPosition;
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

            transform.localPosition = originalLocalPosition + new Vector3(x, y, 0f);

            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        while (Vector3.Distance(transform.localPosition, originalLocalPosition) > 0.01f)
        {
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                originalLocalPosition,
                returnSmoothSpeed * Time.unscaledDeltaTime
            );

            yield return null;
        }

        transform.localPosition = originalLocalPosition;
    }
}