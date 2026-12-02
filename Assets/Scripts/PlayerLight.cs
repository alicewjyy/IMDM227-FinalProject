using UnityEngine;

public class PlayerLight : MonoBehaviour
{
    public Light playerLight;

    public float intensityIncrease = 0.5f;
    public float rangeIncrease = 1.5f;

    public float maxIntensity = 8f;
    public float maxRange = 15f;
    
    public float transitionSpeed = 2f;

    private float targetIntensity;
    private float targetRange;

    private int lightCount = 0;

    void Start()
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

    void Update()
    {
        if (playerLight == null) return;

        playerLight.intensity = Mathf.MoveTowards(
            playerLight.intensity,
            targetIntensity,
            transitionSpeed * Time.deltaTime
        );

        playerLight.range = Mathf.MoveTowards(
            playerLight.range,
            targetRange,
            transitionSpeed * Time.deltaTime
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Light"))
        {
            CollectLight(other.gameObject);
        }
    }

    void CollectLight(GameObject orb)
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

        Destroy(orb);

        Debug.Log("Collected light! Total: " + lightCount);
    }
}
