using Levels.Info;
using UnityEngine;

namespace Levels.Enemies
{
    public class EnemyModel
    {
        private readonly EnemyData _data;
        private float _health;
        private int _nextPoint = 1;

        public EnemyModel(EnemyData data, Vector3 position)
        {
            _data = data;
            _health = data.Health;
            Position = position;
        }

        public Vector3 Position { get; private set; }
        public float TravelledDistance { get; private set; }
        public float Health => _health;
        public float HealthFraction => _health / _data.Health;
        public bool IsAlive => _health > 0;
        public int Damage => _data.AttackPower;
        public int KillReward => _data.KillCost;

        public bool Advance(System.Collections.Generic.IReadOnlyList<Vector3> route, float deltaTime)
        {
            float remaining = _data.Speed * deltaTime;
            while (_nextPoint < route.Count)
            {
                Vector3 target = route[_nextPoint];
                float distance = Vector3.Distance(Position, target);
                if (distance > remaining)
                {
                    Position = Vector3.MoveTowards(Position, target, remaining);
                    TravelledDistance += remaining;
                    return false;
                }

                Position = target;
                TravelledDistance += distance;
                remaining -= distance;
                _nextPoint++;
            }

            return true;
        }

        public void TakeDamage(float amount, BulletType attackType)
        {
            _health = Mathf.Max(0, _health - amount * DamageMultiplier(_data.EnemyType, attackType));
        }

        private static float DamageMultiplier(EnemyType enemy, BulletType attack)
        {
            return (enemy, attack) switch
            {
                (EnemyType.Base, BulletType.Water or BulletType.Fire) => 0.8f,
                (EnemyType.Water or EnemyType.Fire, BulletType.Base) => 0.9f,
                (EnemyType.Water, BulletType.Water) or (EnemyType.Fire, BulletType.Fire) => 0.25f,
                (EnemyType.Water, BulletType.Fire) or (EnemyType.Fire, BulletType.Water) => 2f,
                _ => 1f
            };
        }
    }
}
