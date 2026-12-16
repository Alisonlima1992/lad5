namespace EnemyEditor
{
    public class CPlayerSaveData
    {
        public string Gold { get; set; } = "0";
        public string Damage { get; set; } = "1";
        public string UpgradeCost { get; set; } = "100";
        public int UpgradeLevel { get; set; } = 1;
        public double AttackCooldown { get; set; } = 0.6;
        public string CooldownUpgradeCost { get; set; } = "50";
        public int CooldownLevel { get; set; } = 1;
    }
}
