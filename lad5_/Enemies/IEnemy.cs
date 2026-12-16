namespace EnemyEditor
{
    public interface IEnemy
    {
        string Name { get; }
        string IconName { get; }
        string TypeName { get; }
        BigNumber BaseLife { get; }
        BigNumber CurrentLife { get; }
        BigNumber Gold { get; }
        bool IsDead { get; }

        string LastHitInfo { get; }

        void TakeDamage(BigNumber damage);

        event EnemyEventHandler? Damaged;
    }
}
