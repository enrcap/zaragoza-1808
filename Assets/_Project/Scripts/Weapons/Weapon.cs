using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [SerializeField] protected WeaponData data;

    protected WeaponStats stats;
    protected int loadedShots;
    protected int reserveAmmo;
    protected bool isReloading;

    public bool TryFire()
    {
        return false;
    }

    protected abstract void Fire();

    public void Reload()
    {
    }

    public void RefillAmmo()
    {
    }

    public void ApplyUpgrade(UpgradeData upgrade)
    {
    }
}
