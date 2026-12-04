public class UpgradeStats : WeaponStats
{
    private WeaponStats inner;
    private UpgradeData upgrade;

    public UpgradeStats(WeaponStats inner, UpgradeData upgrade)
    {
        this.inner = inner;
        this.upgrade = upgrade;
    }

    public override float Damage => inner.Damage;
    public override float ReloadTime => inner.ReloadTime;
    public override int ShotsPerLoad => inner.ShotsPerLoad;
}
