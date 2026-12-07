using System.Collections;
using UnityEngine;

public class DisappearedDoor : MonoBehaviour
{
    public PlayerLight playerLight;

    public int requiredLights = 2;
    public float activationDistance = 3f;

    public Transform doorVisual;
    public Collider doorCollider;
    public float disappearDuration = 1.5f;

    public Light doorGlow;
    public float glowIntensity = 4f;
    public ParticleSystem disappearParticles;

    // Door sound effect (directly select AudioClip in Inspector)
    public AudioClip doorSound;

    private bool isOpening = false;

    private void Start()
    {
        if (playerLight == null)
        {
            playerLight = FindFirstObjectByType<PlayerLight>();
        }

        // Automatically find the door collider
        if (doorCollider == null)
        {
            doorCollider = GetComponent<Collider>();
        }

        if (doorGlow != null)
        {
            doorGlow.intensity = 0f;
        }
    }

    private void Update()
    {
        if (isOpening || playerLight == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            playerLight.transform.position
        );

        // Check whether the player has collected enough fires
        if (playerLight.LightCount >= requiredLights &&
            distance <= activationDistance)
        {
            StartCoroutine(OpenDoor());
        }
    }

    private IEnumerator OpenDoor()
    {
        isOpening = true;

        // Play door sound when activated
        if (doorSound != null)
        {
            AudioSource.PlayClipAtPoint(
                doorSound,
                transform.position
            );
        }

        Vector3 originalScale = doorVisual.localScale;

        float timer = 0f;
        float duration = Mathf.Max(disappearDuration, 0.01f);

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / duration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            doorVisual.localScale = Vector3.Lerp(
                originalScale,
                Vector3.zero,
                smoothT
            );

            if (doorGlow != null)
            {
                doorGlow.intensity = Mathf.Sin(t * Mathf.PI)
                                     * glowIntensity;
            }

            yield return null;
        }

        doorVisual.gameObject.SetActive(false);

        // Player can pass through
        if (doorCollider != null)
        {
            doorCollider.enabled = false;
        }

        // Play the disappearing particle effect
        if (disappearParticles != null)
        {
            disappearParticles.Play();
        }

        if (doorGlow != null)
        {
            doorGlow.intensity = 0f;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            activationDistance
        );
    }
}


