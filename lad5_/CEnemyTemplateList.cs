using System.Collections.Generic;
using System.Linq;

namespace EnemyEditor
{

    public class CEnemyTemplateList
    {
        private readonly List<CEnemyTemplate> enemies = new List<CEnemyTemplate>();
        private readonly ISaveList<List<CEnemyTemplate>> serializer = new JsonEnemySaver();

        public void AddEnemy(CEnemyTemplate enemy)
        {
            enemies.Add(enemy);
        }

        public CEnemyTemplate? GetEnemyByName(string name)
        {
            return enemies.FirstOrDefault(e => e.Name == name);
        }

        public CEnemyTemplate? GetEnemyByIndex(int id)
        {
            if (id < 0 || id >= enemies.Count)
                return null;
            return enemies[id];
        }

        public void DeleteEnemyByName(string name)
        {
            var enemy = GetEnemyByName(name);
            if (enemy != null)
                enemies.Remove(enemy);
        }

        public void DeleteEnemyByIndex(int id)
        {
            if (id >= 0 && id < enemies.Count)
                enemies.RemoveAt(id);
        }

        public void ReplaceEnemy(CEnemyTemplate oldEnemy, CEnemyTemplate newEnemy)
        {
            int index = enemies.IndexOf(oldEnemy);
            if (index >= 0)
                enemies[index] = newEnemy;
        }

        public List<string> GetListOfEnemyNames()
        {
            return enemies.Select(e => e.Name).ToList();
        }

        public int Count => enemies.Count;

        public void SaveToFile(string path)
        {
            serializer.Save(enemies, path);
        }

        public void LoadFromFile(string path)
        {
            List<CEnemyTemplate> loaded = serializer.Load(path);
            enemies.Clear();
            enemies.AddRange(loaded);
        }

        public List<CEnemyTemplate> GetEnemies()
        {
            return new List<CEnemyTemplate>(enemies);
        }
    }
}
