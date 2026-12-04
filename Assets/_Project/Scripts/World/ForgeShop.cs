using UnityEngine;

public class ForgeShop : MonoBehaviour, IInteractable
{
    [SerializeField] private WeaponData[] catalog;
    [SerializeField] private UpgradeData[] upgrades;

    public bool CanInteract => false;

    public string GetPrompt()
    {
        return string.Empty;
    }

    public void Interact(PlayerInteractor player)
    {
    }
}
