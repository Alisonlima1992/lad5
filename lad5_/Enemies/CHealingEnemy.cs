using System;

namespace EnemyEditor
{
    public class CHealingEnemy : CEnemy
    {
        private const double HealPart = 0.15;
        private static readonly Random random = new Random();

        public double HealChance { get; private set; }

        public CHealingEnemy(string name, string iconName, BigNumber baseLife, BigNumber gold, double healChance)
            : base(name, iconName, baseLife, gold)
        {
            HealChance = healChance;
        }

        public override string TypeName => $"лечащийся, шанс {HealChance * 100:F0}%";

        public override void TakeDamage(BigNumber damage)
        {
            ApplyDamage(damage);
            LastHitInfo = $"-{damage} HP";

            if (!IsDead && random.NextDouble() < HealChance)
            {
                BigNumber amount = BaseLife * HealPart;
                if (amount.IsZero)
                    amount = new BigNumber(1);
                Heal(amount);
                LastHitInfo += $", вылечился на {amount} HP";
            }

            OnDamaged();
        }
    }
}
