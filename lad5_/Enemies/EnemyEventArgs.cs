using System;

namespace EnemyEditor
{
    public delegate void EnemyEventHandler(object sender, EnemyEventArgs e);

    public class EnemyEventArgs : EventArgs
    {
        public IEnemy? Enemy { get; }
        public string Message { get; }

        public EnemyEventArgs(IEnemy? enemy, string message)
        {
            Enemy = enemy;
            Message = message;
        }
    }
}
