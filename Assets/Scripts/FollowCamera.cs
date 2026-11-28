using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform player;

    public Vector3 offset = new Vector3(0f, 5f, -8f);

    public float smoothSpeed = 2f;

    public float lookHeight = 1.5f;

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 targetPosition = player.position
                                 + player.rotation * offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        Vector3 lookPosition = player.position
                               + Vector3.up * lookHeight;

        transform.LookAt(lookPosition);
    }
}

