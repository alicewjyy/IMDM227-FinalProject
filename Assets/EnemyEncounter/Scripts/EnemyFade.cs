using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;
using System.Collections.Generic;

public class EnemyFade : MonoBehaviour
{
    // fade settings
    public float fadeInDuration = 1.5f;
    public float fadeOutDuration = 1.5f;

    // enemy sound effects
    public AudioSource audioSource;
    public AudioClip spawnSound;
    public AudioClip vanishSound;

    public GameObject enemyVisual;

    private Renderer[] renderers;

    // original and temporary materials
    private List<Material[]> originalMaterials =
        new List<Material[]>();

    private List<Material[]> fadeMaterials =
        new List<Material[]>();

    private List<Material> runtimeMaterials =
        new List<Material>();

    private List<Color> originalColors =
        new List<Color>();

    private float currentOpacity = 0f;
    private bool isVanishing = false;

    public bool IsSpawned { get; private set; } = false;
    public bool IsVanishing => isVanishing;

    private void Awake()
    {
        if (enemyVisual == null)
        {
            enemyVisual = gameObject;
        }

        // get all character renderers
        renderers =
            enemyVisual.GetComponentsInChildren<Renderer>();

        foreach (Renderer enemyRenderer in renderers)
        {
            Material[] originals =
                enemyRenderer.sharedMaterials;

            Material[] copies =
                new Material[originals.Length];

            originalMaterials.Add(originals);

            // create temporary material copies
            for (int i = 0; i < originals.Length; i++)
            {
                if (originals[i] == null)
                    continue;

                Material mat = new Material(originals[i]);

                copies[i] = mat;

                if (mat.HasProperty("_BaseColor"))
                {
                    runtimeMaterials.Add(mat);

                    originalColors.Add(
                        mat.GetColor("_BaseColor")
                    );

                    ConfigureTransparent(mat);
                }
                else
                {
                    Debug.LogWarning(
                        "Unsupported fade material: " +
                        mat.name
                    );
                }
            }

            fadeMaterials.Add(copies);
        }

        // start with transparent material copies
        UseFadeMaterials();
        SetOpacity(0f);
    }

    private void Start()
    {
        // play enemy spawning sound
        if (audioSource != null && spawnSound != null)
        {
            audioSource.PlayOneShot(spawnSound);
        }

        StartCoroutine(SpawnRoutine());
    }

    private void ConfigureTransparent(Material mat)
    {
        // configure URP transparent surface
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);

        // disable alpha clipping during fade
        mat.SetFloat("_AlphaClip", 0f);
        mat.DisableKeyword("_ALPHATEST_ON");

        // disable preserved specular lighting
        if (mat.HasProperty("_BlendModePreserveSpecular"))
        {
            mat.SetFloat(
                "_BlendModePreserveSpecular", 0f
            );
        }

        // configure alpha blending
        mat.SetInt(
            "_SrcBlend", (int)BlendMode.SrcAlpha
        );

        mat.SetInt(
            "_DstBlend", (int)BlendMode.OneMinusSrcAlpha
        );

        mat.SetInt(
            "_SrcBlendAlpha", (int)BlendMode.One
        );

        mat.SetInt(
            "_DstBlendAlpha",
            (int)BlendMode.OneMinusSrcAlpha
        );

        mat.SetInt("_ZWrite", 0);

        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");

        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.DisableKeyword("_ALPHAMODULATE_ON");

        mat.SetOverrideTag(
            "RenderType", "Transparent"
        );

        mat.renderQueue =
            (int)RenderQueue.Transparent;

        // prevent visible shadows during fade
        mat.SetShaderPassEnabled(
            "ShadowCaster", false
        );
    }

    private void UseFadeMaterials()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].sharedMaterials =
                fadeMaterials[i];
        }
    }

    private void RestoreOriginalMaterials()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].sharedMaterials =
                originalMaterials[i];
        }
    }

    private void SetOpacity(float opacity)
    {
        currentOpacity = opacity;

        for (int i = 0; i < runtimeMaterials.Count; i++)
        {
            Color color = originalColors[i];

            color.a *= opacity;

            runtimeMaterials[i].SetColor(
                "_BaseColor", color
            );
        }
    }

    private IEnumerator SpawnRoutine()
    {
        // gradually appear
        yield return StartCoroutine(
            FadeRoutine(0f, 1f, fadeInDuration)
        );

        // restore normal character appearance
        RestoreOriginalMaterials();

        IsSpawned = true;
    }

    private IEnumerator FadeRoutine(
        float startAlpha,
        float endAlpha,
        float duration)
    {
        float timer = 0f;

        duration = Mathf.Max(duration, 0.01f);

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / duration);

            float smoothT =
                Mathf.SmoothStep(0f, 1f, t);

            SetOpacity(
                Mathf.Lerp(
                    startAlpha, endAlpha, smoothT
                )
            );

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

        // play enemy disappearing sound
        if (audioSource != null && vanishSound != null)
        {
            audioSource.PlayOneShot(vanishSound);
        }

        // switch back to transparent materials
        UseFadeMaterials();
        SetOpacity(currentOpacity);

        StartCoroutine(VanishRoutine());
    }

    private IEnumerator VanishRoutine()
    {
        // gradually disappear
        yield return StartCoroutine(
            FadeRoutine(
                currentOpacity,
                0f,
                fadeOutDuration
            )
        );

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        // clean up temporary material copies
        foreach (Material[] copies in fadeMaterials)
        {
            foreach (Material mat in copies)
            {
                if (mat != null)
                    Destroy(mat);
            }
        }
    }
}
