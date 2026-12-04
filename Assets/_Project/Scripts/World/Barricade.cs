using UnityEngine;
using UnityEngine.AI;

public class Barricade : MonoBehaviour, IInteractable, IDamageable
{
    [SerializeField] private int maxPlanks;
    [SerializeField] private NavMeshObstacle obstacle;

    private int planks;

    public bool CanInteract => false;

    public string GetPrompt()
    {
        return string.Empty;
    }

    public void Interact(PlayerInteractor player)
    {
    }

    public void TakeDamage(float amount, Vector3 source)
    {
    }

    public void RemovePlank()
    {
    }

    public void Explode()
    {
    }
}
