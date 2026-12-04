using UnityEngine;

public class CannonStation : MonoBehaviour, IInteractable
{
    [SerializeField] private Camera cannonCamera;

    private bool isReady;

    public bool CanInteract => false;

    public string GetPrompt()
    {
        return string.Empty;
    }

    public void Interact(PlayerInteractor player)
    {
    }
}
