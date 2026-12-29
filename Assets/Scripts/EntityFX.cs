using System.Collections;
using UnityEngine;

public class EntityFX : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    [Header("Hit Flash Settings")]
    [SerializeField] private Material hitFlashMaterial;
    [SerializeField, Min(0f)] private float hitFlashDuration = 0.1f;

    private Material originalMaterial;
    private Coroutine hitFlashCoroutine;
    private Color currentColor;

    [Header("Blink Settings")]
    [SerializeField, Min(0.01f)]
    private float blinkInterval = 0.1f;

    [SerializeField, Range(0f, 1f)]
    private float blinkAlpha = 0.5f;

    private float blinkCounter;
    private bool isBlinking;
    private bool isTransparent;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        currentColor = originalColor;
        originalMaterial = spriteRenderer.sharedMaterial;
    }

    private void Update()
    {
        if (!isBlinking)
        {
            return;
        }

        blinkCounter -= Time.deltaTime;

        if (blinkCounter > 0f)
        {
            return;
        }

        blinkCounter += blinkInterval;
        isTransparent = !isTransparent;

        ApplyBlinkColor();
    }

    public void StartBlink()
    {
        if (isBlinking)
        {
            return;
        }

        isBlinking = true;
        isTransparent = true;

        blinkCounter = blinkInterval;

        ApplyBlinkColor();
    }

    private void ApplyBlinkColor()
    {
        Color color = currentColor;
        if (isTransparent)
        {
            color.a = currentColor.a * blinkAlpha;
        }
        spriteRenderer.color = color;
    }

    public void StopBlink()
    {
        if (!isBlinking)
        {
            return;
        }

        isBlinking = false;
        isTransparent = false;

        blinkCounter = 0f;

        spriteRenderer.color = currentColor;
    }

    public void PlayHitFlash()
    {
        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
        }

        hitFlashCoroutine = StartCoroutine(HitFlashRoutine());
    }
    private IEnumerator HitFlashRoutine()
    {
        spriteRenderer.sharedMaterial = hitFlashMaterial;
        yield return new WaitForSeconds(hitFlashDuration);
        spriteRenderer.sharedMaterial = originalMaterial;
        hitFlashCoroutine = null;
    }

    public void SetColor(Color tintColor)
    {
        spriteRenderer.color = tintColor;
    }


    public void ResetColor()
    {
        spriteRenderer.color = originalColor;
    }
    private void OnDisable()
    {
        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
            hitFlashCoroutine = null;
        }
        spriteRenderer.sharedMaterial = originalMaterial;
        StopBlink();
        ResetColor();
    }
}
