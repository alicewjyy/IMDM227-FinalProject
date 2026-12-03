
using UnityEngine;
using System.Collections;

public class WallTrigger : MonoBehaviour
{
    public GameObject wall;

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !activated)
        {
            activated = true;
            StartCoroutine(ActivateWall());
        }
    }

    private IEnumerator ActivateWall()
    {
        // Wait 2 seconds
        yield return new WaitForSeconds(2f);

        // Make the wall appear
        wall.SetActive(true);
    }
}

