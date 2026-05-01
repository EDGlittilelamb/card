using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorHighlight : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Color highlightedColor;
    private bool isHighlighted = false;
    private Coroutine highlightCoroutine;
    private bool isInitialized = false;

    public float highlightIntensity = 0.3f;
    public float pulseSpeed = 2f;
    public bool enablePulse = true;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (isInitialized) return;

        Transform codeTransform = transform.Find("code");
        if (codeTransform != null)
        {
            spriteRenderer = codeTransform.GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            highlightedColor = GetHighlightedColor(originalColor, highlightIntensity);
        }

        isInitialized = true;
    }

    public void ManualInitialize()
    {
        Initialize();
    }

    private Color GetHighlightedColor(Color baseColor, float intensity)
    {
        float h, s, v;
        Color.RGBToHSV(baseColor, out h, out s, out v);
        v = Mathf.Min(1f, v + intensity);
        s = Mathf.Max(0f, s - intensity * 0.5f);
        return Color.HSVToRGB(h, s, v);
    }

    public void SetHighlight(bool highlight)
    {
        Initialize();
        if (spriteRenderer == null) return;

        isHighlighted = highlight;

        if (highlightCoroutine != null)
        {
            StopCoroutine(highlightCoroutine);
            highlightCoroutine = null;
        }

        if (highlight)
        {
            if (enablePulse)
            {
                highlightCoroutine = StartCoroutine(PulseHighlight());
            }
            else
            {
                spriteRenderer.color = highlightedColor;
            }
        }
        else
        {
            spriteRenderer.color = originalColor;
        }
    }

    private IEnumerator PulseHighlight()
    {
        float time = 0f;
        while (isHighlighted && spriteRenderer != null)
        {
            time += Time.deltaTime * pulseSpeed;
            float pulse = (Mathf.Sin(time) + 1f) / 2f;
            spriteRenderer.color = Color.Lerp(originalColor, highlightedColor, 0.5f + pulse * 0.5f);
            yield return null;
        }
    }

    public void FlashHighlight(float duration = 0.5f)
    {
        Initialize();
        if (spriteRenderer == null) return;
        StartCoroutine(FlashCoroutine(duration));
    }

    private IEnumerator FlashCoroutine(float duration)
    {
        Color tempColor = spriteRenderer.color;
        float elapsed = 0f;
        
        while (elapsed < duration && spriteRenderer != null)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float flash = Mathf.Sin(t * Mathf.PI * 4);
            spriteRenderer.color = Color.Lerp(tempColor, highlightedColor, flash * 0.5f + 0.5f);
            yield return null;
        }
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = tempColor;
        }
    }

    public void UpdateOriginalColor()
    {
        Initialize();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            highlightedColor = GetHighlightedColor(originalColor, highlightIntensity);
        }
    }
}
