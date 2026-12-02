using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 120f;
    public float jumpForce = 5f;

    private Rigidbody rb;

    private Vector2 moveInput;
    private bool jumpRequested;
    private bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Prevent the player from tipping over
        rb.constraints |= RigidbodyConstraints.FreezeRotationX;
        rb.constraints |= RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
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

        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            jumpRequested = true;
        }
    }

    void FixedUpdate()
    {
        // Rotate player left or right
        float turn = moveInput.x;

        Quaternion turnRotation = Quaternion.Euler(
            0f,
            turn * turnSpeed * Time.fixedDeltaTime,
            0f
        );

        rb.MoveRotation(rb.rotation * turnRotation);

        // Move relative to player's facing direction
        Vector3 move = transform.forward * moveInput.y;

        Vector3 velocity = rb.linearVelocity;

        velocity.x = move.x * moveSpeed;
        velocity.z = move.z * moveSpeed;

        rb.linearVelocity = velocity;

        // Jump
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

    void OnCollisionStay(Collision collision)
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

    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}