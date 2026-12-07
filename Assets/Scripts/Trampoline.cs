using UnityEngine;

public class Trampoline : MonoBehaviour
{
    public float bounceForce = 15f;

    public AudioClip bounceSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Play sound
            if (bounceSound != null)
            {
                audioSource.PlayOneShot(bounceSound);
            }

            Rigidbody playerRb =
                collision.gameObject.GetComponent<Rigidbody>();

            if (playerRb != null)
            {
                // Reset downward velocity
                playerRb.linearVelocity = new Vector3(
                    playerRb.linearVelocity.x,
                    0f,
                    playerRb.linearVelocity.z
                );

                // Launch player upward
                playerRb.AddForce(
                    Vector3.up * bounceForce,
                    ForceMode.Impulse
                );
            }
        }
    }
}