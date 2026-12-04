using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float baseMaxHealth;
    [SerializeField] private float regenDelay;
    [SerializeField] private float regenPerSecond;

    private float currentHealth;
    private float maxHealth;
    private float lastDamageTime;

    public bool HasSecondChance { get; set; }

    public void TakeDamage(float amount, Vector3 source)
    {
    }

    public void SetMaxHealth(float value)
    {
    }

    private void Regenerate()
    {
    }

    private void Die()
    {
    }

    public void ResetHealth()
    {
    }
}
