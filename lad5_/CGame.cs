using System;
using System.Collections.Generic;
using System.Linq;

namespace EnemyEditor
{
    public class CGame
    {
        private readonly List<CEnemyTemplate> templates;
        private readonly Random random = new Random();
        private readonly List<CActiveBonus> activeBonuses = new List<CActiveBonus>();

        public CPlayer Player { get; private set; }
        public IEnemy? CurrentEnemy { get; private set; }
        public int EnemiesKilled { get; private set; }

        public string LastHitMessage { get; private set; } = "";

        public CGame(List<CEnemyTemplate> templates)
        {
            this.templates = templates ?? new List<CEnemyTemplate>();
            Player = new CPlayer();
            SpawnNext();
        }

        public void SetPlayer(CPlayer player)
        {
            Player = player;
        }

        public IReadOnlyList<CActiveBonus> ActiveBonuses => activeBonuses;

        public void AddBonus(CActiveBonus bonus) => activeBonuses.Add(bonus);

        public double DamageMultiplier => activeBonuses.Aggregate(1.0, (m, b) => m * b.DamageMultiplier);

        public double CooldownMultiplier => activeBonuses.Aggregate(1.0, (m, b) => m * b.CooldownMultiplier);

        public BigNumber CurrentDamage => Player.Damage * DamageMultiplier;

        public void Update(double delta)
        {
            Player.Update(delta);
            foreach (var bonus in activeBonuses)
                bonus.Update(delta);
            activeBonuses.RemoveAll(b => b.IsExpired);
        }

        public void SpawnNext()
        {
            CEnemyTemplate? template = ChooseTemplate();
            if (template == null)
            {
                CurrentEnemy = null;
                return;
            }

            BigNumber life = new BigNumber(template.BaseLife);
            BigNumber gold = new BigNumber(template.BaseGold);
            for (int i = 0; i < EnemiesKilled; i++)
            {
                life = life * template.LifeModifier;
                gold = gold * template.GoldModifier;
            }
            if (life.IsZero)
                life = new BigNumber(1);

            object[] args = new object[] { template.Name, template.IconName, life, gold }
                .Concat(template.GetSpecialArgs())
                .ToArray();

            CurrentEnemy = EnemyFactory.CreateEnemy(template.EnemyTypeName, args);
        }

        private CEnemyTemplate? ChooseTemplate()
        {
            if (templates.Count == 0)
                return null;

            double sum = templates.Sum(t => t.SpawnChance);
            if (sum <= 0)
                return templates[random.Next(templates.Count)];

            double roll = random.NextDouble() * sum;
            double accumulated = 0;
            foreach (var t in templates)
            {
                accumulated += t.SpawnChance;
                if (roll < accumulated)
                    return t;
            }
            return templates[templates.Count - 1];
        }

        public bool Hit()
        {
            if (CurrentEnemy == null || CurrentEnemy.IsDead)
                return false;

            if (!Player.TryStartAttack(CooldownMultiplier))
                return false;

            CurrentEnemy.TakeDamage(CurrentDamage);
            LastHitMessage = $"{CurrentEnemy.Name}: {CurrentEnemy.LastHitInfo}";

            if (CurrentEnemy.IsDead)
            {
                Player.AddGold(CurrentEnemy.Gold);
                LastHitMessage = $"{CurrentEnemy.Name} побеждён! +{CurrentEnemy.Gold} з.";
                EnemiesKilled++;
                SpawnNext();
            }
            return true;
        }

        public bool TryUpgrade() => Player.TryUpgrade();

        public bool TryUpgradeCooldown() => Player.TryUpgradeCooldown();
    }
}
