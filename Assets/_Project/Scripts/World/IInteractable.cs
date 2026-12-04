public interface IInteractable
{
    bool CanInteract { get; }
    string GetPrompt();
    void Interact(PlayerInteractor player);
}
