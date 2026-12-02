using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCamera : MonoBehaviour
{
    public Transform player;

    public float cameraDistance = 4f;
    public float cameraHeight = 2f;
    public float lookHeight = 1.5f;

    public float rotateSpeed = 90f;

    public float positionSmooth = 10f;
    public float rotationSmooth = 10f;

    private float yaw;

    public Vector3 CameraForward =>
        Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

    public Vector3 CameraRight =>
        Quaternion.Euler(0f, yaw, 0f) * Vector3.right;

    private void Start()
    {
        yaw = player.eulerAngles.y;

        UpdateCameraPosition();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.oKey.isPressed)
            yaw -= rotateSpeed * Time.deltaTime;

        if (keyboard.pKey.isPressed)
            yaw += rotateSpeed * Time.deltaTime;
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        Quaternion cameraRotation =
            Quaternion.Euler(0f, yaw, 0f);

        Vector3 targetPosition =
            player.position +
            Vector3.up * cameraHeight +
            cameraRotation * Vector3.back * cameraDistance;

        float positionFactor =
            1f - Mathf.Exp(-positionSmooth * Time.deltaTime);

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            positionFactor
        );

        Vector3 lookPosition =
            player.position + Vector3.up * lookHeight;

        Quaternion targetRotation =
            Quaternion.LookRotation(
                lookPosition - transform.position
            );

        float rotationFactor =
            1f - Mathf.Exp(-rotationSmooth * Time.deltaTime);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationFactor
        );
    }

    private void UpdateCameraPosition()
    {
        Quaternion cameraRotation =
            Quaternion.Euler(0f, yaw, 0f);

        transform.position =
            player.position +
            Vector3.up * cameraHeight +
            cameraRotation * Vector3.back * cameraDistance;

        Vector3 lookPosition =
            player.position + Vector3.up * lookHeight;

        transform.rotation =
            Quaternion.LookRotation(
                lookPosition - transform.position
            );
    }
}




