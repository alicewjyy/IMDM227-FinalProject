using UnityEngine;

public class WallTeleport : MonoBehaviour
{
    public Transform player;
    public Transform teleportDestination;
    public FollowCamera followCamera;

    public AudioClip teleportSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player touched the wall
        if (other.transform != player &&
            !other.transform.IsChildOf(player))
            return;

        // Play teleport sound
        if (teleportSound != null)
        {
            audioSource.PlayOneShot(teleportSound);
        }

        // Teleport the player
        player.position = teleportDestination.position;

        // Update Unity's physics
        Physics.SyncTransforms();

        // Teleport the camera and its proxy
        followCamera.TeleportCamera();
    }
}

