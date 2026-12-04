using UnityEngine;

[CreateAssetMenu(fileName = "PerkData", menuName = "Zaragoza/Perk Data")]
public class PerkData : ScriptableObject
{
    public string perkName;
    public int price;
    public Sprite icon;
    public PerkEffect effect;
}
