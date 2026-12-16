namespace EnemyEditor
{
    public abstract class CEnemy : IEnemy
    {
        public string Name { get; private set; }
        public string IconName { get; private set; }
        public BigNumber BaseLife { get; private set; }
        public BigNumber CurrentLife { get; protected set; }
        public BigNumber Gold { get; private set; }
        public string LastHitInfo { get; protected set; } = "";

        public abstract string TypeName { get; }

        public bool IsDead => CurrentLife.IsZero;

        public event EnemyEventHandler? Damaged;

        protected CEnemy(string name, string iconName, BigNumber baseLife, BigNumber gold)
        {
            Name = name;
            IconName = iconName;
            BaseLife = baseLife;
            CurrentLife = baseLife;
            Gold = gold;
        }

        public virtual void TakeDamage(BigNumber damage)
        {
            ApplyDamage(damage);
            LastHitInfo = $"-{damage} HP";
            OnDamaged();
        }

        protected void OnDamaged()
        {
            Damaged?.Invoke(this, new EnemyEventArgs(this, LastHitInfo));
        }

        protected void ApplyDamage(BigNumber damage)
        {
            CurrentLife = damage >= CurrentLife ? new BigNumber(0) : CurrentLife - damage;
        }

        protected void Heal(BigNumber amount)
        {
            BigNumber healed = CurrentLife + amount;
            CurrentLife = healed > BaseLife ? BaseLife : healed;
        }
    }
}
