using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SplashLogoFX : MonoBehaviour
{
    [Header("Logo")]
    public RectTransform logo;
    public CanvasGroup logoCanvasGroup;

    [Header("Timing")]
    public float openTime = 0.6f;
    public float stayTime = 1f;
    public float closeTime = 0.5f;

    [Header("Scale FX")]
    public Vector3 startScale = new Vector3(0.2f, 0.2f, 0.2f);
    public Vector3 normalScale = new Vector3(1f, 1f, 1f);
    public Vector3 endScale = new Vector3(1.4f, 1.4f, 1.4f);

    [Header("Scene")]
    public string nextSceneName = "MainMenu";

    void Start()
    {
        StartCoroutine(PlaySplashFX());
    }

    IEnumerator PlaySplashFX()
    {
        logo.localScale = startScale;
        logoCanvasGroup.alpha = 0f;

        float timer = 0f;

        // Open effect
        while (timer < openTime)
        {
            timer += Time.deltaTime;
            float t = timer / openTime;

            logo.localScale = Vector3.Lerp(startScale, normalScale, t);
            logoCanvasGroup.alpha = Mathf.Lerp(0f, 1f, t);

            yield return null;
        }

        logo.localScale = normalScale;
        logoCanvasGroup.alpha = 1f;

        yield return new WaitForSeconds(stayTime);

        timer = 0f;

        // Close effect
        while (timer < closeTime)
        {
            timer += Time.deltaTime;
            float t = timer / closeTime;

            logo.localScale = Vector3.Lerp(normalScale, endScale, t);
            logoCanvasGroup.alpha = Mathf.Lerp(1f, 0f, t);

            yield return null;
        }

        logoCanvasGroup.alpha = 0f;

        SceneManager.LoadScene(nextSceneName);
    }
}