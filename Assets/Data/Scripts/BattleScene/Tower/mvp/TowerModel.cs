using Levels.Info;
using Levels.Info.Tower;
using UnityEngine;

namespace Levels.Tower
{
    public class TowerModel
    {
        private readonly TowerData _data;
        private float _cooldown;
        private TowerLevelInfo Stats => _data.GetUpgrade(Level - 1);

        public TowerModel(TowerData data, Vector3 position)
        {
            _data = data;
            Position = position;
        }

        public Vector3 Position { get; }
        public int Level { get; private set; } = 1;
        public bool IsMaxLevel => Level >= _data.MaxLevel;
        public bool HasValidUpgrade => _data.GetUpgrade(Level)?.IsValid == true;
        public int UpgradePrice => Stats.Price;
        public int SellPrice => Stats.SellPrice;
        public float Distance => Stats.Distance;
        public float Damage => Stats.Damage;
        public BulletType AttackType => _data.Type;
        public TowerTargetPriority TargetPriority => _data.TargetPriority;
        public Sprite Sprite => Stats.Sprite;

        public void Upgrade()
        {
            if (HasValidUpgrade)
                Level++;
        }

        public bool ReadyToAttack(float deltaTime)
        {
            _cooldown = Mathf.Max(0, _cooldown - deltaTime);
            return _cooldown <= 0;
        }

        public void MarkAttack()
        {
            _cooldown = Stats.AttackDelay;
        }
    }
}
