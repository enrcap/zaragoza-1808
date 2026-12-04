using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private WaveData[] waves;
    [SerializeField] private SpawnManager spawnManager;

    private int currentWave;
    private int aliveEnemies;
    private float intermissionTimer;

    public void StartNextWave()
    {
    }

    public void SkipIntermission()
    {
    }

    public void Tick()
    {
    }

    private void HandleEnemyKilled(Enemy enemy, KillType type)
    {
    }

    public void ResetWaves()
    {
    }
}
