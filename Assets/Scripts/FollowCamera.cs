
using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform player;

    public Vector3 offset = new Vector3(0f, 5f, -8f);

    public float smoothSpeed = 2f;

    public float rotationSpeed = 3f;

    public float lookHeight = 1.5f;

    private Vector3 lastPlayerPosition;
    private Quaternion followRotation;

    void Start()
    {
        if (player == null) return;

        lastPlayerPosition = player.position;

        followRotation = Quaternion.LookRotation(player.forward);
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Detect player's movement direction
        Vector3 movement = player.position - lastPlayerPosition;
        lastPlayerPosition = player.position;

        // Ignore vertical movement
        movement.y = 0f;

        // Smoothly rotate camera toward movement direction
        if (movement.magnitude > 0.01f)
        {
            Quaternion targetFollowRotation =
                Quaternion.LookRotation(movement.normalized);

            followRotation = Quaternion.Slerp(
                followRotation,
                targetFollowRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Camera position follows the smoothed direction
        Vector3 targetPosition = player.position
                                 + followRotation * offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        // Camera looks at player
        Vector3 lookPosition = player.position
                               + Vector3.up * lookHeight;

        Quaternion targetRotation = Quaternion.LookRotation(
            lookPosition - transform.position
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}
