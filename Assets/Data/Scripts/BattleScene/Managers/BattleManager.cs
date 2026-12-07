using System;
using System.Collections.Generic;
using Levels.Enemies;
using Levels.Game;
using Levels.Game.Sub;
using Levels.Info;
using Levels.Info.Tower;
using Levels.SignalBus;
using Levels.Spawner;
using Levels.Tower;
using PlayerData;
using Sounds;
using UnityEngine;
using Zenject;

namespace Levels.Managers
{
    public class BattleManager : IFixedTickable, IDisposable
    {
        private const float SpawnInterval = 1.5f;

        private enum State { Ready, Running, Won, Lost }

        private readonly EnemyFabric _enemyFactory;
        private readonly EnemyDataContainer _enemyData;
        private readonly TowerFactory _towerFactory;
        private readonly TowerDataContainer _towerData;
        private readonly MainTowerModel _mainTower;
        private readonly CompanyProgress _progress;
        private readonly LevelInfo _level;
        private readonly Zenject.SignalBus _signals;
        private readonly SoundPlayer _sound;
        private readonly List<(EnemyModel Model, EnemyView View)> _enemies = new();
        private readonly Dictionary<TowerModel, TowerView> _towers = new();

        private State _state;
        private bool _paused;
        private float _previousTimeScale;
        private int _waveIndex;
        private int _nextEnemy;
        private float _spawnTime;
        private EnemyData[] _waveEnemies = Array.Empty<EnemyData>();
        private readonly bool _levelValid;
        private bool _disposed;
        private BattleGateView _gate;

        public event Action OnBattleWin;
        public event Action OnBattleLose;
        public event Action OnWaveStarted;
        public event Action OnWaveFinished;
        public event Action<float> OnMainTowerDamaged;

        public int Health => Mathf.RoundToInt(_mainTower.Health);
        public Wallet Wallet { get; }
        public bool CanStartWave => _levelValid && !_disposed && !_paused &&
            _state == State.Ready && _waveIndex < _level.Waves.Count;
        public bool CanManageTowers => !_disposed && !_paused &&
            (_state == State.Ready || _state == State.Running);

        public BattleManager(EnemyFabric enemyFactory, TowerFactory towerFactory, TowerDataContainer towerData,
            EnemyDataContainer enemyData, MainTowerModel mainTower, CompanyProgress progress,
            LevelInfoContainer levels, LevelSceneInfo sceneInfo, Wallet wallet, Zenject.SignalBus signals, SoundPlayer sound)
        {
            _enemyFactory = enemyFactory;
            _towerFactory = towerFactory;
            _towerData = towerData;
            _mainTower = mainTower;
            _progress = progress;
            _level = levels.GetLevelInfo(sceneInfo.LevelId);
            _signals = signals;
            _sound = sound;
            Wallet = wallet;
            _enemyData = enemyData;

            _levelValid = _level?.Points is { Count: >= 2 } && _level.Waves is { Count: > 0 };
            if (!_levelValid)
                Debug.LogError($"Level '{sceneInfo.LevelId}' needs a registered configuration, a route with at least two points and at least one wave.");

            _mainTower.OnDamaged += ForwardHealth;
        }

        public (int Current, int Total) GetWavesInfo()
        {
            int total = _level?.Waves?.Count ?? 0;
            return (Math.Min(_waveIndex + 1, total), total);
        }

        public void SetGate(BattleGateView gate) => _gate = gate;

        public void Pause()
        {
            if (!CanManageTowers)
                return;

            _paused = true;
            _previousTimeScale = Time.timeScale;
            Time.timeScale = 0;
            _signals.Fire<PauseBattleSignal>();
        }

        public void Resume()
        {
            if (!_paused || _disposed)
                return;

            RestoreTimeScale();
            _signals.Fire<ResumeBattleSignal>();
        }

        public bool StartWave()
        {
            if (!CanStartWave)
                return false;

            var wave = _level.Waves[_waveIndex];
            if (wave?.Enemies == null)
            {
                Debug.LogError($"Wave {_waveIndex + 1} of '{_level.LevelId}' has no enemy list.");
                return false;
            }

            var enemies = new EnemyData[wave.Enemies.Count];
            for (int i = 0; i < enemies.Length; i++)
            {
                string id = wave.Enemies[i];
                var data = _enemyData.GetEnemyData(id);
                if (data == null || data.Health <= 0 || data.Speed <= 0 || data.AttackPower < 0 ||
                    data.KillCost < 0 || float.IsNaN(data.Speed) || float.IsInfinity(data.Speed) ||
                    !_enemyFactory.HasView(data.EnemyType))
                {
                    Debug.LogError($"Wave {_waveIndex + 1} of '{_level.LevelId}' has invalid enemy data for '{id}'.");
                    return false;
                }

                enemies[i] = data;
            }

            _waveEnemies = enemies;
            _nextEnemy = 0;
            _spawnTime = enemies.Length > 0 && _gate != null ? _gate.Open() + 0.06f : 0f;
            _state = State.Running;
            OnWaveStarted?.Invoke();
            return true;
        }

        public void FixedTick() => Tick(Time.fixedDeltaTime);

        private void Tick(float deltaTime)
        {
            if (_state != State.Running || _paused || _disposed)
                return;

            UpdateSpawn(deltaTime);
            MoveEnemies(deltaTime);
            if (_state != State.Running)
                return;

            UpdateTowers(deltaTime);
            if (_nextEnemy == _waveEnemies.Length && _enemies.Count == 0)
                FinishWave();
        }

        public int? GetBuildPrice(BulletType type)
        {
            var data = _towerData.GetTowerData(type);
            return data != null && data.BuildPrice >= 0 && data.GetUpgrade(0)?.IsValid == true &&
                _towerFactory.HasView(type) ? data.BuildPrice : null;
        }

        public bool TryBuild(TowerSpotModel spot, Vector3 position, BulletType type)
        {
            if (!CanManageTowers || spot.Tower != null || GetBuildPrice(type) is not int price ||
                !Wallet.CheckEnough(price))
                return false;

            var tower = new TowerModel(_towerData.GetTowerData(type), position);
            var view = _towerFactory.Create(tower);
            if (view == null)
                return false;

            if (!Wallet.TryDebit(price))
            {
                UnityEngine.Object.Destroy(view.gameObject);
                return false;
            }

            _towers.Add(tower, view);
            spot.Tower = tower;
            Wallet.NotifyBalanceChanged();
            return true;
        }

        public bool CanUpgrade(TowerSpotModel spot)
        {
            var tower = spot.Tower;
            return CanManageTowers && tower != null && tower.HasValidUpgrade && Wallet.CheckEnough(tower.UpgradePrice);
        }

        public bool TryUpgrade(TowerSpotModel spot)
        {
            if (!CanUpgrade(spot) || !_towers.TryGetValue(spot.Tower, out var view) || view == null)
                return false;

            var tower = spot.Tower;
            if (!Wallet.TryDebit(tower.UpgradePrice))
                return false;

            tower.Upgrade();
            view.SetLevel(tower.Level);
            view.UpdateSpriteRenderer(tower.Sprite);
            Wallet.NotifyBalanceChanged();
            return true;
        }

        public bool TrySell(TowerSpotModel spot)
        {
            var tower = spot.Tower;
            if (!CanManageTowers || tower == null || tower.SellPrice < 0 || !_towers.Remove(tower, out var view))
                return false;

            spot.Tower = null;
            if (view != null)
                UnityEngine.Object.Destroy(view.gameObject);

            Wallet.AddCoins(tower.SellPrice);
            return true;
        }

        private void UpdateSpawn(float deltaTime)
        {
            if (_nextEnemy >= _waveEnemies.Length)
                return;

            _spawnTime -= deltaTime;
            if (_spawnTime > 0)
                return;

            var data = _waveEnemies[_nextEnemy++];
            var position = _level.Points[0];
            var view = _enemyFactory.Create(data, position);
            if (_gate != null)
                view.PlayEntrance(_gate.RevealAfterDistance);
            _enemies.Add((new EnemyModel(data, position), view));
            if (_nextEnemy == _waveEnemies.Length && _gate != null)
                _gate.CloseAfterExit(data.Speed);
            _spawnTime += SpawnInterval;
        }

        private void MoveEnemies(float deltaTime)
        {
            for (int i = 0; i < _enemies.Count;)
            {
                var (enemy, view) = _enemies[i];
                if (!enemy.Advance(_level.Points, deltaTime))
                {
                    view.SetPosition(enemy.Position, enemy.TravelledDistance);
                    i++;
                    continue;
                }

                _enemies.RemoveAt(i);
                view.Dispose();
                _mainTower.GetDamage(enemy.Damage);
                if (_mainTower.Health <= 0)
                {
                    _state = State.Lost;
                    OnBattleLose?.Invoke();
                    return;
                }
            }
        }

        private void UpdateTowers(float deltaTime)
        {
            foreach (var (tower, towerView) in _towers)
            {
                if (towerView == null || !tower.ReadyToAttack(deltaTime))
                    continue;

                int index = FindTarget(tower);
                if (index < 0)
                    continue;

                var (enemy, enemyView) = _enemies[index];
                tower.MarkAttack();
                enemy.TakeDamage(tower.Damage, tower.AttackType);
                enemyView.ShowHit(enemy.HealthFraction, TowerView.ShotTravelTime);
                towerView.Attack(enemy.Position);
                _sound.PlayTowerShootSound();

                if (!enemy.IsAlive)
                {
                    _enemies.RemoveAt(index);
                    enemyView.SetDieAnimation(TowerView.ShotTravelTime);
                    Wallet.AddCoins(enemy.KillReward);
                    _sound.PlayEnemyDieSound();
                }
            }
        }

        private int FindTarget(TowerModel tower)
        {
            int target = -1;
            float radiusSquared = tower.Distance * tower.Distance;
            float bestScore = float.PositiveInfinity;
            for (int i = 0; i < _enemies.Count; i++)
            {
                var (enemy, view) = _enemies[i];
                if (!view.IsVisible)
                    continue;
                float distance = (enemy.Position - tower.Position).sqrMagnitude;
                if (distance > radiusSquared)
                    continue;

                float score = tower.TargetPriority switch
                {
                    TowerTargetPriority.ClosestToCore => -enemy.TravelledDistance,
                    TowerTargetPriority.LowestHealth => enemy.Health,
                    TowerTargetPriority.HighestHealth => -enemy.Health,
                    _ => distance
                };
                if (score >= bestScore)
                    continue;

                target = i;
                bestScore = score;
            }

            return target;
        }

        private void FinishWave()
        {
            _waveIndex++;
            if (_waveIndex < _level.Waves.Count)
            {
                _state = State.Ready;
                OnWaveFinished?.Invoke();
                return;
            }

            _state = State.Won;
            _progress.SetPassed(_level.LevelId);
            OnWaveFinished?.Invoke();
            OnBattleWin?.Invoke();
        }

        private void ForwardHealth(float health) => OnMainTowerDamaged?.Invoke(health);

        private void RestoreTimeScale()
        {
            if (!_paused)
                return;

            _paused = false;
            Time.timeScale = _previousTimeScale;
        }

        public void Dispose()
        {
            _disposed = true;
            RestoreTimeScale();
            _mainTower.OnDamaged -= ForwardHealth;
        }
    }
}
