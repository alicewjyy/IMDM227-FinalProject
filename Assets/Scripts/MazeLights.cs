using UnityEngine;

public class MazeLights : MonoBehaviour
{
    public Light targetLight;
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
        //only triggers if object has player tag collides
        if (other.CompareTag("Player") && targetLight != null)
        {
            targetLight.enabled = true;
        }
    }
}
