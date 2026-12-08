
using UnityEngine;
using UnityEngine.AI;

public class EnemyChasing : MonoBehaviour
{
    // chasing settings
    public float moveSpeed = 2.5f;
    public float repathInterval = 0.1f;

    private Transform player;
    private NavMeshAgent agent;
    private EnemyFade enemyFade;

    private float repathTimer = 0f;
    private bool defeated = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyFade = GetComponent<EnemyFade>();
    }

    public void SetTarget(Transform target)
    {
        player = target;
        agent.speed = moveSpeed;
    }

    private void Update()
    {
        if (player == null || defeated ||
            enemyFade == null ||
            !agent.isOnNavMesh)
        {
            return;
        }

        // wait until enemy becomes fully visible
        if (!enemyFade.IsSpawned ||
            enemyFade.IsVanishing)
        {
            agent.isStopped = true;
            return;
        }

        agent.isStopped = false;

        repathTimer += Time.deltaTime;

        // continuously update player's location
        if (repathTimer >= repathInterval)
        {
            repathTimer = 0f;

            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                player.position,
                out hit,
                1.5f,
                agent.areaMask))
            {
                agent.SetDestination(hit.position);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (defeated ||
            enemyFade == null ||
            !enemyFade.IsSpawned ||
            enemyFade.IsVanishing)
        {
            return;
        }

        // detect physical contact with player
        if (player != null &&
            !other.isTrigger &&
            (other.transform == player ||
             other.transform.IsChildOf(player)))
        {
            defeated = true;

            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
            }

            // activate game over UI
            GameOverManager gameOverManager =
                FindFirstObjectByType<GameOverManager>();

            if (gameOverManager != null)
            {
                gameOverManager.ShowGameOver();
            }
            else
            {
                Debug.LogWarning("GameOverManager not found.");
                Time.timeScale = 0f;
            }
        }
    }

    public void HitByFire()
    {
        if (defeated ||
            enemyFade == null ||
            !enemyFade.IsSpawned ||
            enemyFade.IsVanishing)
        {
            return;
        }

        defeated = true;

        // stop enemy movement
        if (agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }

        // disable enemy collider
        Collider col = GetComponent<Collider>();

        if (col != null)
        {
            col.enabled = false;
        }

        // gradually disappear
        enemyFade.Vanish();
    }
}
