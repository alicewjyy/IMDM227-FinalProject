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
                // Freeze horizontal position
                playerRb.constraints =
                    RigidbodyConstraints.FreezePositionX |
                    RigidbodyConstraints.FreezePositionZ |
                    RigidbodyConstraints.FreezeRotation;

                // Reset velocity
                playerRb.linearVelocity = Vector3.zero;

                // Launch player vertically
                playerRb.AddForce(
                    Vector3.up * bounceForce,
                    ForceMode.Impulse
                );
            }
        }
    }
}
