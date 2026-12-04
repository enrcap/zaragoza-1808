public class BaseWeaponStats : WeaponStats
{
    private WeaponData data;

    public BaseWeaponStats(WeaponData data)
    {
        this.data = data;
    }

    public override float Damage => data.damage;
    public override float ReloadTime => data.reloadTime;
    public override int ShotsPerLoad => data.shotsPerLoad;
}
