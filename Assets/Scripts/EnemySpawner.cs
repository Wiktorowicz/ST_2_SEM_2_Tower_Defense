
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject normalEnemyPrefab;
    [SerializeField] private GameObject fastEnemyPrefab;
    [SerializeField] private GameObject heavyEnemyPrefab;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float timeBetweenWaves = 5f;
    [SerializeField] private float startDelay = 2f;

    private readonly int[,] waveConfiguration = {
        { 5, 0, 0 },
        { 7, 0, 0 },
        { 6, 2, 0 },
        { 6, 4, 0 },
        { 5, 6, 0 },
        { 7, 5, 1 },
        { 6, 7, 2 },
        { 5, 8, 4 },
        { 6, 8, 5 },
        { 8, 8, 7 }
    };

    private int currentWave;
    private int enemiesToSpawn;
    private int activeEnemies;
    private bool allWavesCompleted;

    public int CurrentWave => currentWave;
    public int TotalWaves => waveConfiguration.GetLength(0);
    public int EnemiesRemaining => enemiesToSpawn + activeEnemies;
    public bool AllWavesCompleted => allWavesCompleted;

    public event EventHandler<WaveStatusChangedEventArgs> WaveStatusChanged;

    private void Start()
    {
        if (normalEnemyPrefab == null || fastEnemyPrefab == null || heavyEnemyPrefab == null) {
            Debug.LogError("EnemySpawner: Przypisz wszystkie prefabrykaty przeciwników!");
            return;
        }

        StartCoroutine(StartWaves());
    }

    private IEnumerator StartWaves()
    {
        yield return new WaitForSeconds(startDelay);

        for (int wave = 0; wave < TotalWaves; wave++) {
            if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
                yield break;

            currentWave = wave + 1;

            List<GameObject> spawnQueue = CreateSpawnQueue(wave);

            enemiesToSpawn = spawnQueue.Count;
            NotifyWaveStatusChanged();

            Debug.Log("Rozpoczyna się fala " + currentWave);

            while (spawnQueue.Count > 0) {
                if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
                    yield break;

                SpawnEnemy(spawnQueue[0]);
                spawnQueue.RemoveAt(0);

                enemiesToSpawn = spawnQueue.Count;
                NotifyWaveStatusChanged();

                if (spawnQueue.Count > 0)
                    yield return new WaitForSeconds(spawnInterval);
            }

            while (activeEnemies > 0) {
                if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
                    yield break;

                yield return null;
            }

            Debug.Log("Ukończono falę " + currentWave);

            if (wave < TotalWaves - 1)
                yield return new WaitForSeconds(timeBetweenWaves);
        }

        allWavesCompleted = true;
        NotifyWaveStatusChanged();

        Debug.Log("Ukończono wszystkie fale!");
    }

    private List<GameObject> CreateSpawnQueue(int waveIndex)
    {
        List<GameObject> spawnQueue = new List<GameObject>();

        AddEnemiesToQueue(spawnQueue, normalEnemyPrefab, waveConfiguration[waveIndex, 0]);
        AddEnemiesToQueue(spawnQueue, fastEnemyPrefab, waveConfiguration[waveIndex, 1]);
        AddEnemiesToQueue(spawnQueue, heavyEnemyPrefab, waveConfiguration[waveIndex, 2]);

        for (int i = 0; i < spawnQueue.Count; i++) {
            int randomIndex = UnityEngine.Random.Range(i, spawnQueue.Count);
            GameObject temp = spawnQueue[i];
            spawnQueue[i] = spawnQueue[randomIndex];
            spawnQueue[randomIndex] = temp;
        }

        return spawnQueue;
    }

    private void AddEnemiesToQueue(List<GameObject> spawnQueue, GameObject prefab, int amount)
    {
        for (int i = 0; i < amount; i++)
            spawnQueue.Add(prefab);
    }

    private void SpawnEnemy(GameObject enemyPrefab)
    {
        GameObject enemyObject = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        Enemy enemy = enemyObject.GetComponent<Enemy>();

        if (enemy == null) {
            Debug.LogError("Prefab przeciwnika nie posiada komponentu Enemy!");
            Destroy(enemyObject);
            return;
        }

        activeEnemies++;
        enemy.EnemyRemoved += OnEnemyRemoved;
    }

    private void OnEnemyRemoved(object sender, EventArgs e)
    {
        activeEnemies = Mathf.Max(0, activeEnemies - 1);

        Enemy enemy = sender as Enemy;

        if (enemy != null)
            enemy.EnemyRemoved -= OnEnemyRemoved;

        NotifyWaveStatusChanged();
    }

    private void NotifyWaveStatusChanged()
    {
        WaveStatusChanged?.Invoke(this, new WaveStatusChangedEventArgs(currentWave, TotalWaves, EnemiesRemaining, allWavesCompleted));
    }
}

public class WaveStatusChangedEventArgs : EventArgs
{
    public int CurrentWave { get; }
    public int TotalWaves { get; }
    public int EnemiesRemaining { get; }
    public bool AllWavesCompleted { get; }

    public WaveStatusChangedEventArgs(int currentWave, int totalWaves, int enemiesRemaining, bool allWavesCompleted)
    {
        CurrentWave = currentWave;
        TotalWaves = totalWaves;
        EnemiesRemaining = enemiesRemaining;
        AllWavesCompleted = allWavesCompleted;
    }
}
