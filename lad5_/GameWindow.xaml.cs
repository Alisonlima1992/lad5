using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace EnemyEditor
{
    public partial class GameWindow : Window
    {
        private const double TickSeconds = 0.05;

        private readonly CGame game;
        private readonly CBonusController bonuses;
        private readonly List<EnemyIcon> icons;
        private readonly DispatcherTimer timer;
        private readonly ISaveList<CPlayer> playerSaver = new PlayerSaver();
        private readonly string progressPath = Path.Combine(AppContext.BaseDirectory, "progress.json");

        public GameWindow(CEnemyTemplateList templates, List<EnemyIcon> icons)
        {
            InitializeComponent();
            this.icons = icons ?? new List<EnemyIcon>();
            game = new CGame(templates.GetEnemies());
            bonuses = new CBonusController(game);

            game.EnemySpawned += ShowNewEnemy;
            game.EnemySpawned += LogEnemyEvent;
            game.EnemyDamaged += ShowEnemyHealth;
            game.EnemyDamaged += LogEnemyEvent;
            game.EnemyKilled += LogEnemyEvent;
            bonuses.SphereAdded += AddSphereToScene;
            bonuses.SphereRemoved += RemoveSphereFromScene;
            bonuses.SphereRemoved += LogSphereEvent;

            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(TickSeconds) };
            timer.Tick += Timer_Tick;
            Closed += GameWindow_Closed;

            game.Start();
            timer.Start();
            UpdatePlayerUI();
        }

        private void GameWindow_Closed(object? sender, EventArgs e)
        {
            timer.Stop();
            game.EnemySpawned -= ShowNewEnemy;
            game.EnemySpawned -= LogEnemyEvent;
            game.EnemyDamaged -= ShowEnemyHealth;
            game.EnemyDamaged -= LogEnemyEvent;
            game.EnemyKilled -= LogEnemyEvent;
            bonuses.SphereAdded -= AddSphereToScene;
            bonuses.SphereRemoved -= RemoveSphereFromScene;
            bonuses.SphereRemoved -= LogSphereEvent;
        }

        private void ShowNewEnemy(object sender, EnemyEventArgs e)
        {
            IEnemy? enemy = e.Enemy;
            if (enemy == null)
            {
                EnemyNameText.Text = "Нет противников";
                EnemyTypeText.Text = "";
                EnemyHealthText.Text = "";
                EnemyGoldText.Text = "";
                EnemyHealthBar.Value = 0;
                EnemyIconImage.Source = null;
                return;
            }

            EnemyNameText.Text = enemy.Name;
            EnemyTypeText.Text = enemy.TypeName;
            EnemyGoldText.Text = "Награда: " + enemy.Gold + " з.";
            var icon = icons.FirstOrDefault(i => i.Name == enemy.IconName);
            EnemyIconImage.Source = icon != null ? new BitmapImage(new Uri(icon.ImagePath)) : null;
            ShowHealth(enemy);
        }

        private void ShowEnemyHealth(object sender, EnemyEventArgs e)
        {
            if (e.Enemy != null)
                ShowHealth(e.Enemy);
        }

        private void ShowHealth(IEnemy enemy)
        {
            EnemyHealthText.Text = "HP: " + enemy.CurrentLife + " / " + enemy.BaseLife;
            EnemyHealthBar.Value = enemy.CurrentLife.ToDouble() / enemy.BaseLife.ToDouble();
        }

        private void LogEnemyEvent(object sender, EnemyEventArgs e)
        {
            if (e.Enemy != null && e.Message.StartsWith("-"))
                Log($"{e.Enemy.Name}: {e.Message}");
            else
                Log(e.Message);
        }

        private void AddSphereToScene(object sender, SphereEventArgs e)
        {
            BonusScene.Children.Add(e.Sprite);
        }

        private void RemoveSphereFromScene(object sender, SphereEventArgs e)
        {
            BonusScene.Children.Remove(e.Sprite);
        }

        private void LogSphereEvent(object sender, SphereEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Message))
                Log(e.Message);
        }

        private void Log(string message) => LogListBox.Items.Insert(0, message);

        private void Timer_Tick(object? sender, EventArgs e)
        {
            game.Update(TickSeconds);
            bonuses.Update(TickSeconds, new Size(BonusScene.ActualWidth, BonusScene.ActualHeight));
            UpdatePlayerUI();
        }

        private void UpdatePlayerUI()
        {
            CPlayer player = game.Player;
            GoldText.Text = player.Gold.ToString();
            DamageText.Text = game.CurrentDamage.ToString();
            CooldownValueText.Text = (player.AttackCooldown * game.CooldownMultiplier).ToString("F2") + " с";
            KilledText.Text = game.EnemiesKilled.ToString();
            CooldownBar.Value = player.CooldownProgress;

            UpgradeButton.Content = "Улучшить урон (" + player.UpgradeCost + " з.)";
            UpgradeCooldownButton.Content = player.IsCooldownMaxed
                ? "Перезарядка максимальна"
                : "Улучшить перезарядку (" + player.CooldownUpgradeCost + " з.)";

            BonusesText.Text = game.ActiveBonuses.Count == 0
                ? "нет"
                : string.Join("\n", game.ActiveBonuses.Select(b => $"{b.Name}: {b.TimeLeft:F1} с"));
        }


        private void TryHit()
        {
            if (!game.Hit() && game.CurrentEnemy != null)
                Log($"перезарядка: ещё {game.Player.CooldownLeft:F2} с");
            UpdatePlayerUI();
        }

        private void HitButton_Click(object sender, RoutedEventArgs e) => TryHit();

        private void EnemyIconImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) => TryHit();

        private void BonusScene_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (bonuses.MouseClick(e.GetPosition(BonusScene)))
            {
                e.Handled = true;
                UpdatePlayerUI();
            }
        }

        private void UpgradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!game.TryUpgrade())
                MessageBox.Show("Недостаточно золота для улучшения урона.");
            UpdatePlayerUI();
        }

        private void UpgradeCooldownButton_Click(object sender, RoutedEventArgs e)
        {
            if (game.Player.IsCooldownMaxed)
                MessageBox.Show("Перезарядка уже минимальная.");
            else if (!game.TryUpgradeCooldown())
                MessageBox.Show("Недостаточно золота для улучшения перезарядки.");
            UpdatePlayerUI();
        }

        private void SaveProgressButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                playerSaver.Save(game.Player, progressPath);
                Log("прогресс сохранён");
                MessageBox.Show("Прогресс сохранён в файл:\n" + progressPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void LoadProgressButton_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists(progressPath))
            {
                MessageBox.Show("Сохранённого прогресса пока нет.");
                return;
            }

            try
            {
                game.SetPlayer(playerSaver.Load(progressPath));
                Log("прогресс загружен");
                UpdatePlayerUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки прогресса: " + ex.Message);
            }
        }
    }
}
