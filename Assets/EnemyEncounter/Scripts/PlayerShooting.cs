
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    // references
    public PlayerLight playerLight;
    public Transform cameraTransform;
    public Transform firePoint;
    public FireAmmo ammoPrefab;

    // shooting sound
    public AudioSource shootingAudio;
    public AudioClip shootSound;

    private Vector3 shootDirection = Vector3.forward;

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        UpdateShootDirection(keyboard);

        // press F to shoot
        if (keyboard.fKey.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    private void UpdateShootDirection(Keyboard keyboard)
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (keyboard.aKey.isPressed)
            horizontal -= 1f;

        if (keyboard.dKey.isPressed)
            horizontal += 1f;

        if (keyboard.wKey.isPressed)
            vertical += 1f;

        if (keyboard.sKey.isPressed)
            vertical -= 1f;

        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;

        // camera-relative direction
        if (cameraTransform != null)
        {
            forward = cameraTransform.forward;
            right = cameraTransform.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();
        }

        Vector3 direction =
            forward * vertical +
            right * horizontal;

        // remember the last movement direction
        if (direction.sqrMagnitude > 0.001f)
        {
            Vector3 newDirection = direction.normalized;

            if (Vector3.Angle(shootDirection, newDirection) > 1f)
            {
                string aimDirection = "";

                if (vertical > 0)
                    aimDirection = "Forward";
                else if (vertical < 0)
                    aimDirection = "Backward";

                if (horizontal < 0)
                    aimDirection += " Left";
                else if (horizontal > 0)
                    aimDirection += " Right";

                Debug.Log("Aim direction: " + aimDirection.Trim());
            }

            shootDirection = newDirection;
        }
    }

    private void Shoot()
    {
        if (playerLight == null ||
            ammoPrefab == null ||
            firePoint == null)
        {
            return;
        }

        // consume one collected fire
        if (!playerLight.TryConsumeOneFire())
        {
            Debug.Log("No fire available!");
            return;
        }

        // play fire shooting sound
        if (shootingAudio != null && shootSound != null)
        {
            shootingAudio.PlayOneShot(shootSound);
        }

        // spawn projectile
        FireAmmo projectile = Instantiate(
            ammoPrefab,
            firePoint.position,
            Quaternion.LookRotation(shootDirection)
        );

        projectile.Initialize(
            shootDirection,
            transform
        );

        Debug.Log(
            "Fire shot! Remaining fires: " +
            playerLight.LightCount
        );
    }
}
