
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyEncounterTrigger : MonoBehaviour
{
    // references
    public GameObject blockingWall;
    public GameObject enemyPrefab;
    public Transform enemySpawnPoint;
    public Transform player;

    // encounter settings
    public float activationDelay = 2f;

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activated || player == null)
        {
            return;
        }

        // only activate when player enters
        if (!other.isTrigger &&
            (other.transform == player ||
             other.transform.IsChildOf(player)))
        {
            activated = true;

            StartCoroutine(StartEncounter());
        }
    }

    private IEnumerator StartEncounter()
    {
        // wait before activating encounter
        yield return new WaitForSeconds(activationDelay);

        // verify assigned references
        if (blockingWall == null ||
            enemyPrefab == null ||
            enemySpawnPoint == null ||
            player == null)
        {
            Debug.LogWarning("Encounter references missing.");

            activated = false;
            yield break;
        }

        NavMeshHit hit;

        // find valid enemy spawn position
        if (!NavMesh.SamplePosition(
            enemySpawnPoint.position,
            out hit,
            1f,
            NavMesh.AllAreas))
        {
            Debug.LogWarning("Enemy spawn is outside NavMesh.");

            activated = false;
            yield break;
        }

        // activate both blocking walls
        blockingWall.SetActive(true);

        // spawn enemy
        GameObject enemy = Instantiate(
            enemyPrefab,
            hit.position,
            enemySpawnPoint.rotation
        );

        // assign player as enemy's target
        EnemyChasing chaser =
            enemy.GetComponent<EnemyChasing>();

        if (chaser != null)
        {
            chaser.SetTarget(player);
        }

        Debug.Log("Enemy encounter activated!");
    }
}
