
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public float spawnInterval = 3f;

    private void Start()
    {
        InvokeRepeating(
            nameof(SpawnEnemy),
            1f,
            spawnInterval
        );
    }

    private void SpawnEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
            return;

        int randomIndex = Random.Range(0, enemyPrefabs.Length);

        Instantiate(
            enemyPrefabs[randomIndex],
            transform.position,
            Quaternion.identity
        );
    }
}
