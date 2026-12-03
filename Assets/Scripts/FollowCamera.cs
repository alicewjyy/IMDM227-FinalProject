using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCamera : MonoBehaviour
{
    public Transform player;

    public float cameraDistance = 4f;
    public float cameraHeight = 2f;
    public float lookHeight = 1.5f;

    public float rotateSpeed = 90f;
    public float proxyRadius = 0.05f;
    public float proxyFollowSpeed = 8f;
    public float proxyMaxSpeed = 15f;
    public float rotationSmooth = 10f;

    private float yaw;

    private Rigidbody proxyRb;
    private Transform proxyTransform;

    public Vector3 CameraForward =>
        Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

    public Vector3 CameraRight =>
        Quaternion.Euler(0f, yaw, 0f) * Vector3.right;

    private void Start()
    {
        yaw = player.eulerAngles.y;

        CreateCameraProxy();

        transform.position = proxyTransform.position;
        UpdateCameraRotation();
    }

    private void CreateCameraProxy()
    {
        GameObject proxy = new GameObject("CameraProxy");

        Quaternion cameraRotation =
            Quaternion.Euler(0f, yaw, 0f);

        Vector3 initialPosition =
            player.position +
            Vector3.up * cameraHeight +
            cameraRotation * Vector3.back * cameraDistance;

        proxy.transform.position = initialPosition;

        proxyTransform = proxy.transform;

        SphereCollider sphere =
            proxy.AddComponent<SphereCollider>();

        sphere.radius = proxyRadius;

        Rigidbody rb =
            proxy.AddComponent<Rigidbody>();

        rb.useGravity = false;
        rb.mass = 1f;
        rb.linearDamping = 2f;
        rb.angularDamping = 5f;

        rb.interpolation =
            RigidbodyInterpolation.Interpolate;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        rb.constraints =
            RigidbodyConstraints.FreezeRotation;

        proxyRb = rb;

        Collider[] playerColliders =
            player.GetComponentsInChildren<Collider>();

        foreach (Collider playerCollider in playerColliders)
        {
            Physics.IgnoreCollision(
                sphere,
                playerCollider,
                true
            );
        }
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

    private void FixedUpdate()
    {
        if (player == null || proxyRb == null)
            return;

        Quaternion cameraRotation =
            Quaternion.Euler(0f, yaw, 0f);

        Vector3 targetPosition =
            player.position +
            Vector3.up * cameraHeight +
            cameraRotation * Vector3.back * cameraDistance;

        Vector3 direction =
            targetPosition - proxyRb.position;

        Vector3 targetVelocity =
            direction * proxyFollowSpeed;

        targetVelocity = Vector3.ClampMagnitude(
            targetVelocity,
            proxyMaxSpeed
        );

        proxyRb.linearVelocity = targetVelocity;
    }

    private void LateUpdate()
    {
        if (proxyTransform == null || player == null)
            return;

        transform.position = proxyTransform.position;

        UpdateCameraRotation();
    }

public void TeleportCamera()
{
    if (player == null || proxyRb == null)
        return;

    // Calculate the camera's new position
    Quaternion cameraRotation =
        Quaternion.Euler(0f, yaw, 0f);

    Vector3 newPosition =
        player.position +
        Vector3.up * cameraHeight +
        cameraRotation * Vector3.back * cameraDistance;

    // Instantly move the camera proxy
    proxyRb.position = newPosition;
    proxyTransform.position = newPosition;

    // Stop all previous movement
    proxyRb.linearVelocity = Vector3.zero;
    proxyRb.angularVelocity = Vector3.zero;

    // Move the actual camera
    transform.position = newPosition;

    // Update camera direction
    UpdateCameraRotation();
}


    private void UpdateCameraRotation()
    {
        Vector3 lookPosition =
            player.position + Vector3.up * lookHeight;

        Vector3 direction =
            lookPosition - transform.position;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        float rotationFactor =
            1f - Mathf.Exp(-rotationSmooth * Time.deltaTime);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationFactor
        );
    }
}





