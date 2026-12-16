using System.Text.Json.Serialization;

namespace EnemyEditor
{
    public class CNormalEnemyTemplate : CEnemyTemplate
    {
        [JsonIgnore]
        public override string TypeDisplayName => "обычный";
    }
}
