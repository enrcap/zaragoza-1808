using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeData", menuName = "Zaragoza/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    public int level;
    public string upgradeName;
    public int price;
    public float damageMultiplier;
    public float reloadMultiplier;
    public int shotsMultiplier;
}
