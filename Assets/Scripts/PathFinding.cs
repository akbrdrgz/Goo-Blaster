using UnityEngine;

public class Pathfinding : MonoBehaviour
{
    // [SerializeField] WaveConfigSO waveConfig; // REMOVE THIS LINE
    EnemySpawner enemySpawner; // NEW
    WaveConfigSO waveConfig; // NEW (without [SerializeField])
    Transform[] waypoints;
    int waypointIndex = 0;

    void Start()
    {
        enemySpawner = FindFirstObjectByType<EnemySpawner>(); // NEW
        waveConfig = enemySpawner.GetCurrentWave(); // NEW
        waypoints = waveConfig.GetWaypoints();
        transform.position = waveConfig.GetStartingWaypoint().position;
    }

    void Update()
    {
        FollowPath();
    }

    void FollowPath()
    {
        if (waypointIndex < waypoints.Length)
        {
            Vector3 targetPosition = waypoints[waypointIndex].position;
            float moveDelta = waveConfig.GetEnemyMoveSpeed() * Time.deltaTime;
            transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveDelta);
            if (transform.position == targetPosition)
            {
                waypointIndex++;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}