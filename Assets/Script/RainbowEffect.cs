using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainbowEffect : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private bool isRunning = false;
    private Coroutine rainbowCoroutine;
    private bool isInitialized = false;

    public float cycleSpeed = 1f;
    public float saturation = 1f;
    public float value = 1f;
    public float startHue = 0f;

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

        isInitialized = true;
    }

    public void ManualInitialize()
    {
        Initialize();
    }

    private void Start()
    {
        if (spriteRenderer != null)
        {
            StartRainbow();
        }
    }

    private void OnEnable()
    {
        if (spriteRenderer != null && isRunning == false)
        {
            StartRainbow();
        }
    }

    private void OnDisable()
    {
        StopRainbow();
    }

    public void StartRainbow()
    {
        Initialize();
        if (spriteRenderer == null) return;
        
        isRunning = true;
        if (rainbowCoroutine != null)
        {
            StopCoroutine(rainbowCoroutine);
        }
        rainbowCoroutine = StartCoroutine(RainbowCycle());
    }

    public void StopRainbow()
    {
        isRunning = false;
        if (rainbowCoroutine != null)
        {
            StopCoroutine(rainbowCoroutine);
            rainbowCoroutine = null;
        }
    }

    private IEnumerator RainbowCycle()
    {
        float currentHue = startHue;
        
        while (isRunning && spriteRenderer != null)
        {
            currentHue += Time.deltaTime * cycleSpeed;
            currentHue = currentHue % 1f;
            
            Color rainbowColor = Color.HSVToRGB(currentHue, saturation, value);
            spriteRenderer.color = rainbowColor;
            
            yield return null;
        }
    }

    public void SetColorInstant(float hue)
    {
        Initialize();
        if (spriteRenderer == null) return;
        Color rainbowColor = Color.HSVToRGB(hue, saturation, value);
        spriteRenderer.color = rainbowColor;
    }

    public void FlashRainbow(float duration = 1f)
    {
        Initialize();
        if (spriteRenderer == null) return;
        StartCoroutine(FlashRainbowCoroutine(duration));
    }

    private IEnumerator FlashRainbowCoroutine(float duration)
    {
        float elapsed = 0f;
        Color originalColor = spriteRenderer.color;
        
        while (elapsed < duration && spriteRenderer != null)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float hue = t % 1f;
            spriteRenderer.color = Color.HSVToRGB(hue, saturation, value);
            yield return null;
        }
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }
}
