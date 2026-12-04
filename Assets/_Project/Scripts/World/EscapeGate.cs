using UnityEngine;

public class EscapeGate : MonoBehaviour, IInteractable
{
    private bool isOpen;

    public bool CanInteract => false;

    public string GetPrompt()
    {
        return string.Empty;
    }

    public void Interact(PlayerInteractor player)
    {
    }
}
