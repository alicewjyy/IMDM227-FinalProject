using UnityEngine;

public class MazeLights : MonoBehaviour
{
    public Light targetLight;

    // sound effect
    public AudioSource audioSource;
    public AudioClip lightTriggerSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Start with lights off
        if (targetLight != null)
        {
            targetLight.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // //only triggers if object has player tag collides
        // if (other.CompareTag("Player") && targetLight != null)
        // {
        //     targetLight.enabled = true;
        // }

        // only trigger if player collides and light is off
        if (other.CompareTag("Player") && 
            targetLight != null && !targetLight.enabled)
        {
            targetLight.enabled = true;

            // play sound when light is activated
            if (audioSource != null && lightTriggerSound != null)
            {
                audioSource.PlayOneShot(lightTriggerSound);
            }
        }
    }
}
