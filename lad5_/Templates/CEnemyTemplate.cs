using System;
using System.Text.Json.Serialization;

namespace EnemyEditor
{
    public abstract class CEnemyTemplate
    {
        private string name = "unknown";
        private string iconName = "";
        private int baseLife = 10;
        private double lifeModifier = 1;
        private int baseGold = 0;
        private double goldModifier = 1;
        private double spawnChance = 0;

        public string Name
        {
            get { return name; }
            set { name = string.IsNullOrWhiteSpace(value) ? "unknown" : value.Trim(); }
        }

        public string IconName
        {
            get { return iconName; }
            set { iconName = value ?? ""; }
        }

        public int BaseLife
        {
            get { return baseLife; }
            set { baseLife = value > 0 ? value : 1; }
        }

        public double LifeModifier
        {
            get { return lifeModifier; }
            set { lifeModifier = value >= 1 ? value : 1; }
        }

        public int BaseGold
        {
            get { return baseGold; }
            set { baseGold = value >= 0 ? value : 0; }
        }

        public double GoldModifier
        {
            get { return goldModifier; }
            set { goldModifier = value >= 1 ? value : 1; }
        }

        public double SpawnChance
        {
            get { return spawnChance; }
            set { spawnChance = value >= 0 ? value : 0; }
        }
        [JsonIgnore]
        public abstract string TypeDisplayName { get; }

        [JsonIgnore]
        public string EnemyTypeName => GetType().Name.Replace("Template", "");

        public virtual object[] GetSpecialArgs()
        {
            return Array.Empty<object>();
        }

        [JsonIgnore]
        public virtual string SpecialDescription => "";

        public override string ToString()
        {
            string special = SpecialDescription.Length > 0 ? ", " + SpecialDescription : "";
            return $"{Name} [{TypeDisplayName}{special}]";
        }
    }
}
