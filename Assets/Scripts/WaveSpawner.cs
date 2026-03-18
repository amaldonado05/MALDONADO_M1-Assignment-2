using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public Transform playerTarget;

    public int[] enemiesPerWave = { 3, 5, 7 };
    public float timeBetweenSpawns = 1f;
    public float timeBetweenWaves = 3f;

    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves()
    {
        for (int wave = 0; wave < enemiesPerWave.Length; wave++)
        {
            Debug.Log("Starting Wave " + (wave + 1));

            for (int i = 0; i < enemiesPerWave[wave]; i++)
            {
                GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

                EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
                if (movement != null)
                {
                    movement.target = playerTarget;
                }

                yield return new WaitForSeconds(timeBetweenSpawns);
            }

            yield return new WaitForSeconds(timeBetweenWaves);
        }

        Debug.Log("All waves completed!");
    }
}