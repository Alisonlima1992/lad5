namespace EnemyEditor
{
    public class CArmoredEnemy : CEnemy
    {
        public double Armor { get; private set; }

        public CArmoredEnemy(string name, string iconName, BigNumber baseLife, BigNumber gold, double armor)
            : base(name, iconName, baseLife, gold)
        {
            Armor = armor;
        }

        public override string TypeName => $"бронированный, броня {Armor}%";

        public override void TakeDamage(BigNumber damage)
        {
            BigNumber reduced = damage * ((100 - Armor) / 100);
            if (reduced.IsZero)
                reduced = new BigNumber(1);

            ApplyDamage(reduced);
            LastHitInfo = $"-{reduced} HP (броня поглотила {Armor}%)";
            OnDamaged();
        }
    }
}
