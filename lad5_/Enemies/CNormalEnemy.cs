namespace EnemyEditor
{
    public class CNormalEnemy : CEnemy
    {
        public CNormalEnemy(string name, string iconName, BigNumber baseLife, BigNumber gold)
            : base(name, iconName, baseLife, gold)
        {
        }

        public override string TypeName => "обычный";
    }
}
