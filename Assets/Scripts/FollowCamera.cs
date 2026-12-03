using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCamera : MonoBehaviour
{
    // Player
    public Transform player;

    // Camera Position
    public float cameraDistance = 1.5f;
    public float cameraHeight = 3f;
    public float lookHeight = 1.5f;

    // Camera Rotation
    public float rotateSpeed = 80f;
    public float rotationSmooth = 8f;
    public float minPitch = -30f;
    public float maxPitch = 45f;

    // Camera Collision
    public float proxyRadius = 0.25f;
    public float proxySmoothTime = 0.08f;

    private float yaw;
    private float pitch;

    private Rigidbody proxyRb;
    private Transform proxyTransform;

    private Vector3 proxySmoothVelocity;

    public Vector3 CameraForward =>
        Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

    public Vector3 CameraRight =>
        Quaternion.Euler(0f, yaw, 0f) * Vector3.right;

    private void Start()
    {
        yaw = player.eulerAngles.y;
        pitch = 0f;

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

        if (keyboard.leftArrowKey.isPressed)
            yaw -= rotateSpeed * Time.deltaTime;

        if (keyboard.rightArrowKey.isPressed)
            yaw += rotateSpeed * Time.deltaTime;

        if (keyboard.upArrowKey.isPressed)
            pitch += rotateSpeed * Time.deltaTime;

        if (keyboard.downArrowKey.isPressed)
            pitch -= rotateSpeed * Time.deltaTime;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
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

        Vector3 smoothPosition =
            Vector3.SmoothDamp(
                proxyRb.position,
                targetPosition,
                ref proxySmoothVelocity,
                proxySmoothTime,
                Mathf.Infinity,
                Time.fixedDeltaTime
            );

        Vector3 targetVelocity =
            (smoothPosition - proxyRb.position) /
            Time.fixedDeltaTime;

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

        Quaternion cameraRotation =
            Quaternion.Euler(0f, yaw, 0f);

        Vector3 newPosition =
            player.position +
            Vector3.up * cameraHeight +
            cameraRotation * Vector3.back * cameraDistance;

        proxyRb.position = newPosition;
        proxyTransform.position = newPosition;

        proxyRb.linearVelocity = Vector3.zero;
        proxyRb.angularVelocity = Vector3.zero;

        proxySmoothVelocity = Vector3.zero;

        transform.position = newPosition;

        UpdateCameraRotation();
    }

    private void UpdateCameraRotation()
    {
        if (player == null)
            return;

        Vector3 lookPosition =
            player.position + Vector3.up * lookHeight;

        Vector3 lookDirection =
            lookPosition - transform.position;

        if (lookDirection.sqrMagnitude < 0.001f)
            return;

        Quaternion baseRotation =
            Quaternion.LookRotation(lookDirection);

        Quaternion targetRotation =
            baseRotation * Quaternion.Euler(-pitch, 0f, 0f);

        float rotationFactor =
            1f - Mathf.Exp(-rotationSmooth * Time.deltaTime);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationFactor
        );
    }
}







