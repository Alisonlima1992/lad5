using System.IO;
using System.Text.Json;

namespace EnemyEditor
{
    public class PlayerSaver : ISaveList<CPlayer>
    {
        private readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

        public CPlayer Load(string path)
        {
            if (!File.Exists(path))
                return new CPlayer();

            string json = File.ReadAllText(path);
            CPlayerSaveData data = JsonSerializer.Deserialize<CPlayerSaveData>(json, options) ?? new CPlayerSaveData();
            return new CPlayer(data);
        }

        public void Save(CPlayer player, string path)
        {
            string json = JsonSerializer.Serialize(player.ToSaveData(), options);
            File.WriteAllText(path, json);
        }
    }
}
