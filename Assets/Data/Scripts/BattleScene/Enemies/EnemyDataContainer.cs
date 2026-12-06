using System.Collections.Generic;
using Levels.Info;
using UnityEngine;

namespace Levels.Enemies
{
    [CreateAssetMenu(fileName = "EnemiesData", menuName = "Game/Enemies Data")]

    public class EnemyDataContainer : ScriptableObject
    {
        [SerializeField] private List<EnemyData> _enemies;

        public EnemyData GetEnemyData(string id) =>
            string.IsNullOrEmpty(id) ? null : _enemies?.Find(enemy => enemy?.EnemyId == id);
    }
}
