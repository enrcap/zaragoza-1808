using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, IDamageable, IPoolable
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;

    private EnemyData data;
    private IEnemyBrain brain;
    private float currentHealth;

    public Barricade TargetBarricade { get; set; }
    public bool IsDead { get; private set; }

    public void Init(EnemyData data, int wave, IEnemyBrain brain)
    {
    }

    private void Update()
    {
    }

    public void TakeDamage(float amount, Vector3 source)
    {
    }

    public void OnTakenFromPool()
    {
    }

    public void OnReturnedToPool()
    {
    }

    private void Die()
    {
    }
}
