using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<GamePhase> OnPhaseChanged;
    public static event Action<int> OnWaveStarted;
    public static event Action<int> OnWaveCompleted;
    public static event Action<float> OnIntermissionTick;
    public static event Action<Enemy> OnEnemyHit;
    public static event Action<Enemy, KillType> OnEnemyKilled;
    public static event Action<int> OnPointsChanged;
    public static event Action<int, int> OnAmmoChanged;
    public static event Action<float, Vector3> OnPlayerDamaged;
    public static event Action OnPlayerDied;
    public static event Action<string> OnShopItemUnlocked;

    public static void RaisePhaseChanged(GamePhase phase) => OnPhaseChanged?.Invoke(phase);
    public static void RaiseWaveStarted(int wave) => OnWaveStarted?.Invoke(wave);
    public static void RaiseWaveCompleted(int wave) => OnWaveCompleted?.Invoke(wave);
    public static void RaiseIntermissionTick(float secondsLeft) => OnIntermissionTick?.Invoke(secondsLeft);
    public static void RaiseEnemyHit(Enemy enemy) => OnEnemyHit?.Invoke(enemy);
    public static void RaiseEnemyKilled(Enemy enemy, KillType type) => OnEnemyKilled?.Invoke(enemy, type);
    public static void RaisePointsChanged(int points) => OnPointsChanged?.Invoke(points);
    public static void RaiseAmmoChanged(int loaded, int reserve) => OnAmmoChanged?.Invoke(loaded, reserve);
    public static void RaisePlayerDamaged(float amount, Vector3 source) => OnPlayerDamaged?.Invoke(amount, source);
    public static void RaisePlayerDied() => OnPlayerDied?.Invoke();
    public static void RaiseShopItemUnlocked(string itemName) => OnShopItemUnlocked?.Invoke(itemName);
}
