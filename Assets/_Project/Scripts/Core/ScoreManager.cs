using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int pointsPerHit;
    [SerializeField] private int pointsPerKill;
    [SerializeField] private int headshotBonus;
    [SerializeField] private int pointsPerMeleeKill;
    [SerializeField] private int pointsPerSapperKill;
    [SerializeField] private int pointsPerPlank;
    [SerializeField] private int maxRepairPointsPerWave;
    [SerializeField] private int pointsPerWaveNumber;
    [SerializeField] private int pointsPerOfficerKill;
    [SerializeField] private int victoryBonus;
    [SerializeField] private int pointsPerEscapeSecond;

    private int points;
    private int totalScore;
    private int repairPointsThisWave;
    private int kills;
    private int headshots;
    private int shotsFired;
    private int shotsHit;

    public int Points => points;

    public void AddPoints(int amount)
    {
    }

    public bool TrySpend(int amount)
    {
        return false;
    }

    public int GetFinalScore(bool won, float timeLeft)
    {
        return 0;
    }

    public void ResetScore()
    {
    }

    private void HandleEnemyKilled(Enemy enemy, KillType type)
    {
    }
}
