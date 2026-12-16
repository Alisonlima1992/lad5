using System.Text.Json.Serialization;

namespace EnemyEditor
{
    public class CHealingEnemyTemplate : CEnemyTemplate
    {
        private double healChance = 0.2;

        public double HealChance
        {
            get { return healChance; }
            set { healChance = value > 0 && value <= 1 ? value : 0.2; }
        }

        [JsonIgnore]
        public override string TypeDisplayName => "лечащийся";

        [JsonIgnore]
        public override string SpecialDescription => $"шанс лечения {HealChance * 100:F0}%";

        public override object[] GetSpecialArgs()
        {
            return new object[] { HealChance };
        }
    }
}
