using UnityEngine;

[CreateAssetMenu(fileName = "WaveData", menuName = "Zaragoza/Wave Data")]
public class WaveData : ScriptableObject
{
    public int waveNumber;
    public int riflemen;
    public int skirmishers;
    public int sappers;
    public int grenadiers;
    public int cuirassiers;
    public bool hasOfficer;
    public float spawnInterval;
    public int maxAlive;
    public float intermissionTime;
    public WeaponData[] newWeapons;
}
