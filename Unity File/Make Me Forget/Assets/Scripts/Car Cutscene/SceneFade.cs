using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// This script controls the fade in canvas

public class SceneFade : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration = 1.5f;

    private bool hasFaded = false;

    private void Start()
    {
        // Keep the screen black when the scene starts
        Color color = fadeImage.color;
        color.a = 1f;
        fadeImage.color = color;

        fadeImage.raycastTarget = true;
    }

    // Called from Dialogue Fade Trigger Script
    public void StartFadeIn()
    {
        if (hasFaded)
            return;

        hasFaded = true;
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);

            Color color = fadeImage.color;
            color.a = alpha;
            fadeImage.color = color;

            yield return null;
        }

        Color finalColor = fadeImage.color;
        finalColor.a = 0f;
        fadeImage.color = finalColor;

        fadeImage.raycastTarget = false;
    }
}

