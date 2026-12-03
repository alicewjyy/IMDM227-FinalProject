
using UnityEngine;

public class Trampoline : MonoBehaviour
{
    public float bounceForce = 15f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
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
