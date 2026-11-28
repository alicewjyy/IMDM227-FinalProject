
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;

    // Jump settings
    public float jumpForce = 5f;
    public float gravity = -9.81f;

    private float verticalVelocity = 0f;
    private bool isGrounded = true;

    void Update()
    {
        Vector2 input = Vector2.zero;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.wKey.isPressed)
            input.y += 1f;

        if (keyboard.sKey.isPressed)
            input.y -= 1f;

        if (keyboard.aKey.isPressed)
            input.x -= 1f;

        if (keyboard.dKey.isPressed)
            input.x += 1f;

        Vector3 move = new Vector3(input.x, 0f, input.y);

        move = move.normalized;

        transform.position += move * moveSpeed * Time.deltaTime;

        // Jump
        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            verticalVelocity = jumpForce;
            isGrounded = false;
        }

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;

        transform.position += Vector3.up * verticalVelocity * Time.deltaTime;

        // Ground check
        if (transform.position.y <= 0f)
        {
            transform.position = new Vector3(
                transform.position.x,
                0f,
                transform.position.z
            );

            verticalVelocity = 0f;
            isGrounded = true;
        }
    }
}

