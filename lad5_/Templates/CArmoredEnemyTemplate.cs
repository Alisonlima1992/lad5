using System.Text.Json.Serialization;

namespace EnemyEditor
{
    public class CArmoredEnemyTemplate : CEnemyTemplate
    {
        private double armor = 25;

        public double Armor
        {
            get { return armor; }
            set { armor = value > 0 && value <= 90 ? value : 25; }
        }

        [JsonIgnore]
        public override string TypeDisplayName => "бронированный";

        [JsonIgnore]
        public override string SpecialDescription => $"броня {Armor}%";

        public override object[] GetSpecialArgs()
        {
            return new object[] { Armor };
        }
    }
}
