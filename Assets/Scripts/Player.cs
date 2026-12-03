using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    public float acceleration = 20f;
    public float deceleration = 25f;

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



