
using UnityEngine;
using System.Collections;

public class EnemyFade : MonoBehaviour
{
    // animation settings
    public float fadeInDuration = 1.5f;
    public float fadeOutDuration = 1.5f;

    private Material[] materials;
    private bool isVanishing = false;
    public bool IsSpawned { get; private set; } = false;
    public bool IsVanishing => isVanishing;

    private void Awake()
    {
        // get individual material instances
        Renderer enemyRenderer = GetComponentInChildren<Renderer>();
        materials = enemyRenderer.materials;

        // enemy starts completely invisible
        SetOpacity(0f);
    }

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        yield return StartCoroutine(
            FadeRoutine(0f, 1f, fadeInDuration));

        IsSpawned = true;
    }

    private void SetOpacity(float opacity)
    {
        foreach (Material mat in materials)
        {
            Color color = mat.GetColor("_BaseColor");

            color.a = opacity;

            mat.SetColor("_BaseColor", color);
        }
    }

    private IEnumerator FadeRoutine(float startAlpha,
                                    float endAlpha,
                                    float duration)
    {
        float timer = 0f;

        duration = Mathf.Max(duration, 0.01f);

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / duration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            float opacity = Mathf.Lerp(
                startAlpha, endAlpha, smoothT
            );

            SetOpacity(opacity);

            yield return null;
        }

        SetOpacity(endAlpha);
    }

    public void Vanish()
    {
        if (isVanishing)
            return;

        isVanishing = true;

        StopAllCoroutines();

        StartCoroutine(VanishRoutine());
    }

    private IEnumerator VanishRoutine()
    {
        float currentAlpha =
            materials[0].GetColor("_BaseColor").a;

        yield return StartCoroutine(
            FadeRoutine(currentAlpha, 0f, fadeOutDuration)
        );

        Destroy(gameObject);
    }
}
