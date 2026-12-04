using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;

    private Dictionary<EnemyData, ObjectPool<Enemy>> enemyPools = new Dictionary<EnemyData, ObjectPool<Enemy>>();

    public Enemy SpawnEnemy(EnemyData data)
    {
        return null;
    }

    public void Despawn(Enemy enemy)
    {
    }

    public void ReturnAllToPool()
    {
    }
}
