using System.Collections; // NEW - Required for IEnumerator
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] WaveConfigSO[] waveConfigs; // NEW - Array of waves
    [SerializeField] float timeBetweenWaves = 1f; // NEW - Delay between waves
    [SerializeField] bool isLooping;
    WaveConfigSO currentWave; // NEW - Now set dynamically
    Coroutine spawnCoroutine;

    // void Start()
    // {
    //     StartCoroutine(SpawnEnemies()); // NEW - Start the coroutine
    // }

    IEnumerator SpawnEnemies() // NEW - Coroutine signature
    {
        do // NEW - Start of do-while loop
        {
            foreach (WaveConfigSO wave in waveConfigs)
            {
                currentWave = wave;
                for (int i = 0; i < currentWave.GetEnemyCount(); i++)
                {
                    Instantiate(
                        currentWave.GetEnemyPrefab(i),
                        currentWave.GetStartingWaypoint().position,
                        Quaternion.identity,
                        transform);

                    yield return new WaitForSeconds(currentWave.GetRandomEnemySpawnTime());
                }
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        } while (isLooping); // NEW - End of do-while loop, check if we should repeat
    }

    public WaveConfigSO GetCurrentWave()
    {
        return currentWave;
    }

    //start spawning enemies
    public void StartSpawning()
    {
        if (spawnCoroutine == null) // Prevent multiple coroutines from starting
        {
            spawnCoroutine = StartCoroutine(SpawnEnemies());
        }
    }
    
    //stop enemy spawner
    public void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }
}