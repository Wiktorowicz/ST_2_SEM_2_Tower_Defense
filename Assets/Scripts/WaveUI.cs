using TMPro;
using UnityEngine;

public class WaveUI : MonoBehaviour
{
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text enemiesText;

    private EnemySpawner enemySpawner;

    private void Start()
    {
        enemySpawner = FindFirstObjectByType<EnemySpawner>();

        if (enemySpawner == null) {
            Debug.LogError("WaveUI: Nie znaleziono EnemySpawner!");
            return;
        }

        enemySpawner.WaveStatusChanged += OnWaveStatusChanged;

        UpdateWaveUI(enemySpawner.CurrentWave, enemySpawner.TotalWaves, enemySpawner.EnemiesRemaining, enemySpawner.AllWavesCompleted);
    }

    private void OnWaveStatusChanged(object sender, WaveStatusChangedEventArgs e)
    {
        UpdateWaveUI(e.CurrentWave, e.TotalWaves, e.EnemiesRemaining, e.AllWavesCompleted);
    }

    private void UpdateWaveUI(int currentWave, int totalWaves, int enemiesRemaining, bool completed)
    {
        if (waveText != null) {
            waveText.text = completed ? "UKOŃCZONO WSZYSTKIE FALE" : "FALA: " + currentWave + " / " + totalWaves;
        }

        if (enemiesText != null) {
            enemiesText.text = completed ? "Wszystkie fale ukończone!" : "Przeciwnicy: " + enemiesRemaining;
        }
    }

    private void OnDestroy()
    {
        if (enemySpawner != null) {
            enemySpawner.WaveStatusChanged -= OnWaveStatusChanged;
        }
    }
}