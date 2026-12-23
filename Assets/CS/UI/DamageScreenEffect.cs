
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DamageScreenEffect : MonoBehaviour
{
    public static DamageScreenEffect Instance;

    [Header("Blood Overlay")]
    public Image bloodOverlay;

    [Header("Effect Settings")]
    [Range(0f, 1f)]
    public float maxAlpha = 0.75f;

    public float fadeInDuration = 0.08f;
    public float fadeOutDuration = 0.8f;

    private Coroutine effectCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (bloodOverlay != null)
        {
            Color color = bloodOverlay.color;
            color.a = 0f;
            bloodOverlay.color = color;
        }
    }

    public void ShowDamageEffect()
    {
        if (bloodOverlay == null)
            return;

        if (effectCoroutine != null)
            StopCoroutine(effectCoroutine);

        effectCoroutine = StartCoroutine(DamageEffectRoutine());
    }

    private IEnumerator DamageEffectRoutine()
    {
        Color color = bloodOverlay.color;

        // Fade In
        float timer = 0f;

        while (timer < fadeInDuration)
        {
            timer += Time.unscaledDeltaTime;

            color.a = Mathf.Lerp(
                0f,
                maxAlpha,
                timer / fadeInDuration
            );

            bloodOverlay.color = color;

            yield return null;
        }

        color.a = maxAlpha;
        bloodOverlay.color = color;

        // Fade Out
        timer = 0f;

        while (timer < fadeOutDuration)
        {
            timer += Time.unscaledDeltaTime;

            color.a = Mathf.Lerp(
                maxAlpha,
                0f,
                timer / fadeOutDuration
            );

            bloodOverlay.color = color;

            yield return null;
        }

        color.a = 0f;
        bloodOverlay.color = color;

        effectCoroutine = null;
    }
}
