
using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimation : MonoBehaviour
{
    public Animator animator;

    private NavMeshAgent agent;
    private EnemyFade enemyFade;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyFade = GetComponent<EnemyFade>();
    }

    private void Update()
    {
        if (animator == null ||
            agent == null ||
            enemyFade == null)
        {
            return;
        }

        // check whether the enemy is moving
        bool isMoving =
            agent.isOnNavMesh &&
            !agent.isStopped &&
            agent.velocity.sqrMagnitude > 0.01f &&
            enemyFade.IsSpawned &&
            !enemyFade.IsVanishing;

        // switch between idle and walk
        animator.SetBool("IsMoving", isMoving);
    }
}
