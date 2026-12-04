using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // adjustable parameters
	public float moveSpeed = 5f;
    public float jumpForce = 5f;
    
	public float acceleration = 20f;
    public float deceleration = 25f;
    public float wallBounceForce = 2f;
    public float wallBounceDuration = 0.12f;
    public float wallBounceCooldown = 0.35f;
    public float minImpactSpeed = 2f;
    public float airBounceMultiplier = 0.7f;

    private float bounceTimer = 0f;
    private float bounceCooldownTimer = 0f;
    private Vector3 previousVelocity;

    // get the transform of camera
	public Transform cameraTransform;
    // get player's rigidbody
	private Rigidbody rb;
	// save WASD input
    private Vector2 moveInput;
	
	// jump/ground detection
    private bool jumpRequested;
    private bool isGrounded;

    // initialize
	private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // prevent the player from tipping over
        rb.constraints |= RigidbodyConstraints.FreezeRotation;
        // make the camera movement smoother
		rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void Update()
    {
        // get current keyboard
		Keyboard keyboard = Keyboard.current;

        // use Vector2 to store 2D input
		moveInput = Vector2.zero;

        if (keyboard.wKey.isPressed)
            moveInput.y += 1f;

        if (keyboard.sKey.isPressed)
            moveInput.y -= 1f;

        if (keyboard.aKey.isPressed)
            moveInput.x -= 1f;

        if (keyboard.dKey.isPressed)
            moveInput.x += 1f;

        // limit diagonal movement speed
		moveInput = Vector2.ClampMagnitude(moveInput, 1f);

        // jump condition: spacebar pressed & player is grounded
		if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        // update collision cooldown
        bounceCooldownTimer = Mathf.Max(0f, bounceCooldownTimer - Time.fixedDeltaTime);

        if (bounceTimer > 0f)
        {
            bounceTimer -= Time.fixedDeltaTime;
            jumpRequested = false;
            return;
        }

        // get the camera's forward direction
        Vector3 forward = cameraTransform.forward;
        // keep only the horizontal direction of the camera 
		// to prevent different camera angles from affecting movement
		forward.y = 0f;
		// normalize the vectors to ensure consistent movement magnitude
        forward.Normalize();

        // get the camera's right direction
        Vector3 right = cameraTransform.right;
        right.y = 0f;
        right.Normalize();

        // WASD movement relative to camera
        Vector3 moveDirection = forward * moveInput.y + right * moveInput.x;

        // limit diagonal movement speed
		moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        // calculate acceleration and deceleration
		Vector3 velocity = rb.linearVelocity;

        Vector3 targetVelocity = moveDirection * moveSpeed;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
        float rate;
        if (moveInput.sqrMagnitude > 0f)
        {
            rate = acceleration;
        } else
        {
            rate = deceleration;
        }
        horizontalVelocity = Vector3.MoveTowards
		(horizontalVelocity, targetVelocity, rate * Time.fixedDeltaTime );

        velocity.x = horizontalVelocity.x;
		velocity.z = horizontalVelocity.z;

        rb.linearVelocity = velocity;
        // Save movement velocity before collision with wall
        previousVelocity = rb.linearVelocity;


        // apply jump force
		if (jumpRequested && isGrounded)
        {
            rb.AddForce( Vector3.up * jumpForce, ForceMode.Impulse );
			// prevent the player from jumping repeatedly while in the air
            isGrounded = false;
        }
        jumpRequested = false;
    }
    

	// wall bounce
	private void OnCollisionEnter(Collision collision)
    {
        // prevent repeated bouncing
        if (bounceCooldownTimer > 0f)
        {
            return;
        } 

        foreach (ContactPoint contact in collision.contacts)
        {
            if (Mathf.Abs(contact.normal.y) > 0.3f)
            {
                continue;
            }

            Vector3 wallNormal = contact.normal;
            wallNormal.y = 0f;
            wallNormal.Normalize();

            float impactSpeed = -Vector3.Dot(previousVelocity, wallNormal);

            if (impactSpeed < minImpactSpeed)
            {
                continue;
            }

            // calculate knockback direction
            float bounceForce = wallBounceForce;

            if (!isGrounded)
            {
                bounceForce *= airBounceMultiplier;
            }

            Vector3 bounceVelocity = wallNormal * bounceForce;

            rb.linearVelocity = new Vector3(
                bounceVelocity.x,
                rb.linearVelocity.y,
                bounceVelocity.z
            );

            bounceTimer = wallBounceDuration;
            bounceCooldownTimer = wallBounceCooldown;

            return;
        }
    }

	// ground check
    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

	// prevent air jumps
    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}



