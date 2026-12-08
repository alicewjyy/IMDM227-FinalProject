
using UnityEngine;

public class FireAmmo : MonoBehaviour
{
    // projectile settings
    public float moveSpeed = 12f;
    public float lifeTime = 3f;
    public float hitRadius = 0.175f;

    private Vector3 direction;
    private Transform owner;
    private bool initialized = false;

    public void Initialize(Vector3 shootDirection,
                           Transform player)
    {
        direction = shootDirection.normalized;
        owner = player;

        initialized = true;

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (!initialized || Time.timeScale == 0f)
        {
            return;
        }

        float distance = moveSpeed * Time.deltaTime;

        // detect colliders along the projectile's path
        RaycastHit[] hits = Physics.SphereCastAll(
            transform.position,
            hitRadius,
            direction,
            distance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide
        );

        // find the closest valid hit
        Collider closestCollider = null;
        float closestDistance = Mathf.Infinity;

        foreach (RaycastHit hit in hits)
        {
            Collider col = hit.collider;

            // ignore the player and its children
            if (col.transform == owner ||
                col.transform.IsChildOf(owner))
            {
                continue;
            }

            EnemyChasing enemy =
                col.GetComponentInParent<EnemyChasing>();

            // ignore unrelated trigger colliders
            if (col.isTrigger && enemy == null)
            {
                continue;
            }

            if (hit.distance < closestDistance)
            {
                closestCollider = col;
                closestDistance = hit.distance;
            }
        }

        if (closestCollider != null)
        {
            EnemyChasing enemy =
                closestCollider.GetComponentInParent<EnemyChasing>();

            if (enemy != null)
            {
                enemy.HitByFire();

                Debug.Log("Fire hit enemy!");
            }
            else
            {
                Debug.Log("Fire hit obstacle.");
            }

            Destroy(gameObject);
            return;
        }

        // move projectile forward
        transform.position += direction * distance;
    }
}
