using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Zaragoza/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public int price;
    public int shotsPerLoad;
    public float damage;
    public float bayonetDamage;
    public float reloadTime;
    public int reserveAmmo;
    public int pellets;
    public int pierceCount;
    public int availableFromWave;
    public Weapon prefab;
}
