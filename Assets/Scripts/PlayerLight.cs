using UnityEngine;
using System.Collections;

public class PlayerLight : MonoBehaviour
{
    [Header("Player Light")]
    public Light playerLight;

    public float intensityIncrease = 0.5f;
    public float rangeIncrease = 1.5f;

    public float maxIntensity = 8f;
    public float maxRange = 15f;
    
    public float transitionSpeed = 2f;

    [Header("Collection")]
    public float collectRadius = 2.5f;
    public float collectAnimationDuration = 0.6f;
    public float orbitHeight = 1.2f;
    public float orbitRadius = 0.8f;
    public float orbitSpeed = 720f;

    [Header("Feedback")]
    public float pickupFlashIntensity = 1.2f;
    public float pickupFlashRange = 1.5f;
    public float flashFadeSpeed = 4f;

    private float targetIntensity;
    private float targetRange;
    private float flashIntensityBonus = 0f;
    private float flashRangeBonus = 0f;

    private int lightCount = 0;
    public int LightCount => lightCount;

    // void Start()
    // {
    //     if (playerLight == null)
    //     {
    //         playerLight = GetComponent<Light>();
    //     }

    //     if (playerLight != null)
    //     {
    //         targetIntensity = playerLight.intensity;
    //         targetRange = playerLight.range;
    //     }
    // }

    // void Update()
    // {
    //     if (playerLight == null) return;

    //     playerLight.intensity = Mathf.MoveTowards(
    //         playerLight.intensity,
    //         targetIntensity,
    //         transitionSpeed * Time.deltaTime
    //     );

    //     playerLight.range = Mathf.MoveTowards(
    //         playerLight.range,
    //         targetRange,
    //         transitionSpeed * Time.deltaTime
    //     );
    // }

    // void OnTriggerEnter(Collider other)
    // {
    //     if (other.CompareTag("Light"))
    //     {
    //         CollectLight(other.gameObject);
    //     }
    // }

    // void CollectLight(GameObject orb)
    // {
    //     lightCount++;

    //     targetIntensity = Mathf.Min(
    //         targetIntensity + intensityIncrease,
    //         maxIntensity
    //     );

    //     targetRange = Mathf.Min(
    //         targetRange + rangeIncrease,
    //         maxRange
    //     );

    //     Destroy(orb);

    //     Debug.Log("Collected light! Total: " + lightCount);
    // }

    private void Start()
    {
        if (playerLight == null)
        {
            playerLight = GetComponent<Light>();
        }

        if (playerLight != null)
        {
            targetIntensity = playerLight.intensity;
            targetRange = playerLight.range;
        }
    }

    private void Update()
    {
        if (playerLight == null) return;

        DetectNearbyLights();

        flashIntensityBonus = Mathf.MoveTowards(
            flashIntensityBonus,
            0f,
            flashFadeSpeed * Time.deltaTime
        );

        flashRangeBonus = Mathf.MoveTowards(
            flashRangeBonus,
            0f,
            flashFadeSpeed * Time.deltaTime
        );

        playerLight.intensity = Mathf.MoveTowards(
            playerLight.intensity,
            targetIntensity + flashIntensityBonus,
            transitionSpeed * Time.deltaTime
        );

        playerLight.range = Mathf.MoveTowards(
            playerLight.range,
            targetRange + flashRangeBonus,
            transitionSpeed * Time.deltaTime
        );
    }

    private void DetectNearbyLights()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, collectRadius);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Light"))
            {
                CollectibleLight collectible = hit.GetComponent<CollectibleLight>();

                if (collectible != null && !collectible.isBeingCollected)
                {
                    StartCoroutine(CollectLightRoutine(collectible));
                }
                else if (collectible == null)
                {
                    // fallback if no CollectibleLight script exists
                    StartCoroutine(CollectLightRoutineFromGameObject(hit.gameObject));
                }
            }
        }
    }

    private IEnumerator CollectLightRoutine(CollectibleLight collectible)
    {
        collectible.isBeingCollected = true;

        Collider col = collectible.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Light orbLight = collectible.GetComponentInChildren<Light>();
        ParticleSystem ps = collectible.GetComponentInChildren<ParticleSystem>();

        Vector3 startPos = collectible.transform.position;
        Vector3 startScale = collectible.transform.localScale;

        float timer = 0f;

        while (timer < collectAnimationDuration)
        {
            timer += Time.deltaTime;
            float t = timer / collectAnimationDuration;

            float angle = t * orbitSpeed;
            Vector3 orbitOffset =
                Quaternion.Euler(0f, angle, 0f) * (Vector3.right * orbitRadius);

            Vector3 targetPos =
                transform.position + Vector3.up * orbitHeight + orbitOffset;

            collectible.transform.position = Vector3.Lerp(startPos, targetPos, t);
            collectible.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);

            if (orbLight != null)
            {
                orbLight.intensity = Mathf.Lerp(orbLight.intensity, 0f, t);
                orbLight.range = Mathf.Lerp(orbLight.range, 0f, t);
            }

            yield return null;
        }

        ApplyLightUpgrade();

        if (ps != null)
        {
            ps.Stop();
        }

        Destroy(collectible.gameObject);
    }

    private IEnumerator CollectLightRoutineFromGameObject(GameObject orb)
    {
        orb.tag = "Untagged";

        Collider col = orb.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Light orbLight = orb.GetComponentInChildren<Light>();
        ParticleSystem ps = orb.GetComponentInChildren<ParticleSystem>();

        Vector3 startPos = orb.transform.position;
        Vector3 startScale = orb.transform.localScale;

        float timer = 0f;

        while (timer < collectAnimationDuration)
        {
            timer += Time.deltaTime;
            float t = timer / collectAnimationDuration;

            float angle = t * orbitSpeed;
            Vector3 orbitOffset =
                Quaternion.Euler(0f, angle, 0f) * (Vector3.right * orbitRadius);

            Vector3 targetPos =
                transform.position + Vector3.up * orbitHeight + orbitOffset;

            orb.transform.position = Vector3.Lerp(startPos, targetPos, t);
            orb.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);

            if (orbLight != null)
            {
                orbLight.intensity = Mathf.Lerp(orbLight.intensity, 0f, t);
                orbLight.range = Mathf.Lerp(orbLight.range, 0f, t);
            }

            yield return null;
        }

        ApplyLightUpgrade();

        if (ps != null)
        {
            ps.Stop();
        }

        Destroy(orb);
    }

    private void ApplyLightUpgrade()
    {
        lightCount++;

        targetIntensity = Mathf.Min(
            targetIntensity + intensityIncrease,
            maxIntensity
        );

        targetRange = Mathf.Min(
            targetRange + rangeIncrease,
            maxRange
        );

        flashIntensityBonus += pickupFlashIntensity;
        flashRangeBonus += pickupFlashRange;

        Debug.Log("Collected light! Total: " + lightCount);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, collectRadius);
    }
}
