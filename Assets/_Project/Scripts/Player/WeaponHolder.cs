using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    [SerializeField] private MeleeWeapon knife;

    private Weapon[] slots = new Weapon[2];
    private int currentIndex;

    public float ReloadMultiplier { get; set; } = 1f;

    public Weapon CurrentWeapon => slots[currentIndex];

    public void Equip(int index)
    {
    }

    public void AddWeapon(WeaponData data)
    {
    }

    public void ResetLoadout()
    {
    }
}
