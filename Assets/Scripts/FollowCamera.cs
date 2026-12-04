using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCamera : MonoBehaviour
{
    // player
    public Transform player;

    // camera position
    public float cameraDistance = 1.5f;
    public float cameraHeight = 3f;
    public float lookHeight = 1.5f;

    // camera rotation
    public float rotateSpeed = 80f;
    public float rotationSmooth = 8f;
    public float minPitch = -30f;
    public float maxPitch = 45f;

    // camera collision
    public float proxyRadius = 0.25f;
    public float proxySmoothTime = 0.08f;

    // camera horizontal / vertical rotation angles
	private float yaw;
    private float pitch;

    // camera proxy
	private Rigidbody proxyRb;
    private Transform proxyTransform;
    private Vector3 proxySmoothVelocity;

   
	// calculate horizontal movement directions based on camera rotation, 
	// allowing the player to move relative to the camera 
	// without being affected by vertical rotation
	public Vector3 CameraForward =>
        Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

    public Vector3 CameraRight =>
        Quaternion.Euler(0f, yaw, 0f) * Vector3.right;

    // initialize
	private void Start()
    {
        yaw = player.eulerAngles.y;
        pitch = 0f;

		// prevent camera wall clipping using a proxy
        CreateCameraProxy();
		// move the main camera to the proxy's position
        transform.position = proxyTransform.position;

        UpdateCameraRotation();
    }

    private void CreateCameraProxy()
    {
        GameObject proxy = new GameObject("CameraProxy");

		// calculate initial state
        Quaternion cameraRotation = Quaternion.Euler(0f, yaw, 0f);

        Vector3 initialPosition = player.position + Vector3.up * cameraHeight +
        cameraRotation * Vector3.back * cameraDistance;

        proxy.transform.position = initialPosition;
        proxyTransform = proxy.transform;

        // configurable camera proxy collider
		SphereCollider sphere =
            proxy.AddComponent<SphereCollider>();
        sphere.radius = proxyRadius;

        // add rigidbody
		Rigidbody rb = proxy.AddComponent<Rigidbody>();
        rb.useGravity = false;

        // make it smoother
		rb.interpolation =
            RigidbodyInterpolation.Interpolate;
       
        proxyRb = rb;

		// ignore player's collision
        Collider[] playerColliders =
            player.GetComponentsInChildren<Collider>();

        foreach (Collider playerCollider in playerColliders)
        { Physics.IgnoreCollision( sphere, playerCollider, true );
        } 
	}

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        // camera rotation conversion
		if (keyboard.leftArrowKey.isPressed)
            yaw -= rotateSpeed * Time.deltaTime;

        if (keyboard.rightArrowKey.isPressed)
            yaw += rotateSpeed * Time.deltaTime;

        if (keyboard.upArrowKey.isPressed)
            pitch += rotateSpeed * Time.deltaTime;

        if (keyboard.downArrowKey.isPressed)
            pitch -= rotateSpeed * Time.deltaTime;

        // limit vertical camera rotation
		pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private void FixedUpdate()
    {
		// calculate the target camera state
        Quaternion cameraRotation =
            Quaternion.Euler(0f, yaw, 0f);

        Vector3 targetPosition = player.position + Vector3.up * cameraHeight +
        cameraRotation * Vector3.back * cameraDistance;

        // smooth movement function
		Vector3 smoothPosition = Vector3.SmoothDamp(
    	proxyRb.position,
    	targetPosition,
    	ref proxySmoothVelocity,
   		proxySmoothTime,
    	Mathf.Infinity,
    	Time.fixedDeltaTime
		);

		// move the proxy using the physics system
        Vector3 targetVelocity =
            (smoothPosition - proxyRb.position) /
            Time.fixedDeltaTime;
        proxyRb.linearVelocity = targetVelocity;
    }

    // update camera state
	private void LateUpdate()
    {
        transform.position = proxyTransform.position;

        UpdateCameraRotation();
    }

	// when player is teleported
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

    // set where camera look at
	private void UpdateCameraRotation()
    {
        Vector3 lookPosition =
            player.position + Vector3.up * lookHeight;

        Vector3 lookDirection =
            lookPosition - transform.position;
		
		// check for a near-zero direction vector to prevent invalid camera rotation
        if (lookDirection.sqrMagnitude < 0.001f)
            return;

        // calculate the base camera rotation to face the player
		Quaternion baseRotation =
            Quaternion.LookRotation(lookDirection);

        Quaternion targetRotation =
            baseRotation * Quaternion.Euler(-pitch, 0f, 0f);

        // smooth rotation
		float rotationFactor =
            1f - Mathf.Exp(-rotationSmooth * Time.deltaTime);

        transform.rotation = Quaternion.Slerp( transform.rotation,
		targetRotation, rotationFactor );
    }
}







