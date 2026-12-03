
using UnityEngine;

public class WallTrigger : MonoBehaviour
{
    public GameObject wall;

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !activated)
        {
            // Make the wall appear
            wall.SetActive(true);

            activated = true;
        }
    }
}
