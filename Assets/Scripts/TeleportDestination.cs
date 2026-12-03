
using UnityEngine;

public class WallTeleport : MonoBehaviour
{
    public Transform player;
    public Transform teleportDestination;
    public FollowCamera followCamera;

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player touched the wall
        if (other.transform != player &&
            !other.transform.IsChildOf(player))
            return;

        // Teleport the player
        player.position = teleportDestination.position;

        // Update Unity's physics
        Physics.SyncTransforms();

        // Teleport the camera and its proxy
        followCamera.TeleportCamera();
    }
}

