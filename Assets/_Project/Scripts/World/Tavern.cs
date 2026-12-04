using UnityEngine;

public class Tavern : MonoBehaviour, IInteractable
{
    [SerializeField] private PerkData[] perks;

    public bool CanInteract => false;

    public string GetPrompt()
    {
        return string.Empty;
    }

    public void Interact(PlayerInteractor player)
    {
    }
}
