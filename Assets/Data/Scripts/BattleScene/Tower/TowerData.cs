using UnityEngine;
using System.Collections.Generic;

namespace Levels.Info.Tower
{
    public enum TowerTargetPriority
    {
        ClosestToTower,
        ClosestToCore,
        LowestHealth,
        HighestHealth
    }

    [System.Serializable]
    public class TowerData
    {
        [SerializeField] private BulletType _type;
        [SerializeField] private TowerTargetPriority _targetPriority;
        [SerializeField] private int _buildPrice = 100;
        [SerializeField] private List<TowerLevelInfo> towerUpdateNext = null;
        public BulletType Type => _type;
        public TowerTargetPriority TargetPriority => _targetPriority;
        public int MaxLevel => towerUpdateNext?.Count ?? 0;
        public int BuildPrice => _buildPrice;
        public TowerLevelInfo GetUpgrade(int index)
        {
            return index >= 0 && index < MaxLevel ? towerUpdateNext[index] : null;
        }
    }

    [System.Serializable]
    public class TowerLevelInfo
    {
        [SerializeField] private float _attackDelay;
        [SerializeField] private float _damage;
        [SerializeField] private int _price;
        [SerializeField] private int _sellPrice;
        [SerializeField] private float _distance;
        [SerializeField] private Sprite _sprite;
        public float AttackDelay => _attackDelay;
        public float Damage => _damage;
        public float Distance => _distance;
        public int Price => _price;
        public int SellPrice => _sellPrice;
        public Sprite Sprite => _sprite;

        public bool IsValid => _price >= 0 && _sellPrice >= 0 && IsNonNegativeFinite(_attackDelay) &&
            IsNonNegativeFinite(_damage) && IsNonNegativeFinite(_distance);

        private static bool IsNonNegativeFinite(float value) => value >= 0 && !float.IsInfinity(value);
    }
}
