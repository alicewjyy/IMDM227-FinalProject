using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    public float acceleration = 20f;
    public float deceleration = 25f;
    [Header("Wall Collision")]
    public float wallBounceForce = 2f;
    public float wallBounceDuration = 0.12f;
    public float wallBounceCooldown = 0.35f;
    public float minImpactSpeed = 2f;
    public float airBounceMultiplier = 0.7f;

    private float bounceTimer = 0f;
    private float bounceCooldownTimer = 0f;
    private Vector3 previousVelocity;

    public Transform cameraTransform;

    private Rigidbody rb;
    private Vector2 moveInput;

    private bool jumpRequested;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Prevent the player from tipping over
        rb.constraints |= RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Automatically find Main Camera if not assigned
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        moveInput = Vector2.zero;

        if (keyboard.wKey.isPressed)
            moveInput.y += 1f;

        if (keyboard.sKey.isPressed)
            moveInput.y -= 1f;

        if (keyboard.aKey.isPressed)
            moveInput.x -= 1f;

        if (keyboard.dKey.isPressed)
            moveInput.x += 1f;

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);

        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        // Update collision cooldown
        bounceCooldownTimer = Mathf.Max(0f, bounceCooldownTimer - Time.fixedDeltaTime);

        if (bounceTimer > 0f)
        {
            bounceTimer -= Time.fixedDeltaTime;
            jumpRequested = false;
            return;
        }

        if (cameraTransform == null)
        {
            return;
        }

        // Get the camera's forward direction
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        forward.Normalize();

        // Get the camera's right direction
        Vector3 right = cameraTransform.right;
        right.y = 0f;
        right.Normalize();

        // WASD movement relative to camera
        Vector3 moveDirection =
            forward * moveInput.y +
            right * moveInput.x;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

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
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity,
            targetVelocity,
            rate * Time.fixedDeltaTime
        );
           

        velocity.x = moveDirection.x * moveSpeed;
        velocity.z = moveDirection.z * moveSpeed;

        rb.linearVelocity = velocity;
        // Save movement velocity before collision with wall
        previousVelocity = rb.linearVelocity;

        if (jumpRequested && isGrounded)
        {
            rb.AddForce(
                Vector3.up * jumpForce,
                ForceMode.Impulse
            );

            isGrounded = false;
        }

        jumpRequested = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Prevent repeated bouncing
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

            // Calculate knockback direction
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

    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}



