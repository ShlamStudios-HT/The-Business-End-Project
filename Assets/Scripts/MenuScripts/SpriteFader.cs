using UnityEngine;
using System.Collections;
using System.Diagnostics;

public class SpriteFader : MonoBehaviour
{
    [Header("Fade Settings")]
    [Tooltip("Fade in time.")]
    public float fadeInTime = 1.0f;

    [Tooltip("Fade out time.")]
    public float fadeOutTime = 1.0f;

    private SpriteRenderer spriteRenderer;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        // Start the fades
        if (spriteRenderer != null)
        {
            fadeCoroutine = StartCoroutine(FadeRoutine());
        }
    }

    private void OnDisable()
    {
        // Stop the fades
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }
    }

    private IEnumerator FadeRoutine()
    {
        while (true)
        {
            // Fades in
            yield return Fade(0f, 1f, fadeInTime);

            // Fades out
            yield return Fade(1f, 0f, fadeOutTime);
        }
    }

    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        if (spriteRenderer == null) yield break;

        float elapsed = 0f;
        Color color = spriteRenderer.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            color.a = Mathf.Lerp(startAlpha, endAlpha, t);
            spriteRenderer.color = color;
            yield return null;
        }

        color.a = endAlpha;
        spriteRenderer.color = color;
    }
}



