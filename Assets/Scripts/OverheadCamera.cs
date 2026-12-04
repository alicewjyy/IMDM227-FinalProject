
using UnityEngine;

public class OverheadCamera : MonoBehaviour
{
    public Transform player;
    public float height = 20f;

    private void LateUpdate()
    {
        if (player == null)
            return;

        // Follow the player from above
        transform.position = new Vector3(
            player.position.x,
            player.position.y + height,
            player.position.z
        );

    }
}
