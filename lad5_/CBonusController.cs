using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Shapes;

namespace EnemyEditor
{
    public delegate void SphereEventHandler(object sender, SphereEventArgs e);

    public class SphereEventArgs : EventArgs
    {
        public Ellipse Sprite { get; }
        public string Message { get; }

        public SphereEventArgs(Ellipse sprite, string message)
        {
            Sprite = sprite;
            Message = message;
        }
    }

    public class CBonusController
    {
        private const double MinSpawnInterval = 3;
        private const double MaxSpawnInterval = 6;
        private const double SphereLifetime = 3;
        private const double MinSize = 30;
        private const double MaxSize = 42;

        private readonly List<CCollectable> spheres = new List<CCollectable>();
        private readonly Random rng = new Random();
        private readonly CGame game;
        private double timeToNextSpawn;

        public event SphereEventHandler? SphereAdded;
        public event SphereEventHandler? SphereRemoved;

        public CBonusController(CGame game)
        {
            this.game = game;
            timeToNextSpawn = NextInterval();
        }

        private double NextInterval() => rng.NextDouble() * (MaxSpawnInterval - MinSpawnInterval) + MinSpawnInterval;

        public void Update(double delta, Size sceneSize)
        {
            timeToNextSpawn -= delta;
            if (timeToNextSpawn <= 0)
            {
                SpawnSphere(sceneSize);
                timeToNextSpawn = NextInterval();
            }

            for (int i = spheres.Count - 1; i >= 0; i--)
            {
                if (spheres[i].updateLifetime(delta))
                    RemoveSphere(spheres[i], "");
            }
        }

        private void SpawnSphere(Size sceneSize)
        {
            if (sceneSize.Width <= MaxSize || sceneSize.Height <= MaxSize)
                return;

            double size = rng.NextDouble() * (MaxSize - MinSize) + MinSize;
            var position = new Point(rng.NextDouble() * (sceneSize.Width - size),
                                     rng.NextDouble() * (sceneSize.Height - size));

            CCollectable sphere = rng.Next(3) switch
            {
                0 => new CDamageBoostSphere(position, size, SphereLifetime),
                1 => new CCooldownBoostSphere(position, size, SphereLifetime),
                _ => new CGoldSphere(position, size, SphereLifetime)
            };

            spheres.Add(sphere);
            SphereAdded?.Invoke(this, new SphereEventArgs(sphere.getSprite(), ""));
        }

        private void RemoveSphere(CCollectable sphere, string message)
        {
            spheres.Remove(sphere);
            SphereRemoved?.Invoke(this, new SphereEventArgs(sphere.getSprite(), message));
        }

        public bool MouseClick(Point mousePosition)
        {
            for (int i = spheres.Count - 1; i >= 0; i--)
            {
                string? message = spheres[i].onClick(game, mousePosition);
                if (message != null)
                {
                    RemoveSphere(spheres[i], message);
                    return true;
                }
            }
            return false;
        }
    }
}
