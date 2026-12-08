
using UnityEngine;
using UnityEngine.AI;

public class EnemyAudio : MonoBehaviour
{
    // audio reference
    public AudioSource footstepAudio;

    private NavMeshAgent agent;
    private EnemyFade enemyFade;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyFade = GetComponent<EnemyFade>();
    }

    private void Update()
    {
        if (footstepAudio == null ||
            agent == null ||
            enemyFade == null)
        {
            return;
        }

        // check whether the enemy is walking
        bool isMoving =
            agent.isOnNavMesh &&
            !agent.isStopped &&
            agent.velocity.sqrMagnitude > 0.01f &&
            enemyFade.IsSpawned &&
            !enemyFade.IsVanishing &&
            Time.timeScale > 0f;

        if (isMoving)
        {
            // start looping footsteps
            if (!footstepAudio.isPlaying)
            {
                footstepAudio.Play();
            }
        }
        else
        {
            // stop footsteps when enemy stops moving
            if (footstepAudio.isPlaying)
            {
                footstepAudio.Stop();
            }
        }
    }
}
