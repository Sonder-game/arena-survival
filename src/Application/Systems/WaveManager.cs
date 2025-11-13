using Godot;
using ArenaSurvival.Domain.Data;
using ArenaSurvival.Application.Builders;
using System.Collections.Generic;

namespace ArenaSurvival.Application.Systems
{
    public partial class WaveManager : Node
    {
        public event System.Action WaveCompleted = null!;

        private MultiplayerSpawner _enemySpawner = null!;
        private List<Node> _aliveEnemies = new ();
        private int _currentWaveNumber = 0;

        public override void _Ready()
        {
            _enemySpawner = new MultiplayerSpawner { SpawnPath = GetPath() };
            AddChild(_enemySpawner);
        }

        public void StartWave(int waveNumber)
        {
            if (!Multiplayer.IsServer()) return;

            _currentWaveNumber = waveNumber;
            var waveData = ResourceLoader.Load<WaveData>($"res://data/waves/wave_{waveNumber}.tres");

            foreach (var spawnInfo in waveData.Spawns)
            {
                for (int i = 0; i < spawnInfo.Count; i++)
                {
                    var enemy = EnemyBuilder.CreateEnemy(spawnInfo.EnemyData);
                    _enemySpawner.AddChild(enemy);
                    _aliveEnemies.Add(enemy);
                    enemy.TreeExiting += () => OnEnemyDefeated(enemy);
                }
            }
            GD.Print($"Wave {waveNumber} started with {_aliveEnemies.Count} enemies.");
        }

        private void OnEnemyDefeated(Node enemy)
        {
            _aliveEnemies.Remove(enemy);
            if (_aliveEnemies.Count == 0)
            {
                GD.Print($"Wave {_currentWaveNumber} completed.");
                WaveCompleted?.Invoke();
            }
        }
    }
}
