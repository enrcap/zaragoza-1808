using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Zaragoza/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public float maxHealth;
    public float healthGrowthPerWave;
    public float speed;
    public float damage;
    public float attackRange;
    public float attackInterval;
    public float plankInterval;
    public int killPoints;
    public Enemy prefab;
    public bool useAgentBrain;
}
