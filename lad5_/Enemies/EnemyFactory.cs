using System;
using System.Linq;
using System.Reflection;

namespace EnemyEditor
{
    public static class EnemyFactory
    {
        public static IEnemy CreateEnemy(string typeName, params object[] args)
        {
            Type? type = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t => t.Name == typeName && typeof(IEnemy).IsAssignableFrom(t) && !t.IsAbstract);

            if (type == null)
                throw new ArgumentException($"Тип противника \"{typeName}\" не найден.");

            object? instance = Activator.CreateInstance(type, args);
            return instance as IEnemy
                ?? throw new InvalidOperationException($"Не удалось создать противника типа {typeName}.");
        }
    }
}
