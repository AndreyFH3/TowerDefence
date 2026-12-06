using UnityEngine;
using System.Collections.Generic;

namespace Levels.Info
{
    [CreateAssetMenu(fileName = "LevelData", menuName = "Game/Level Data")]
    public class LevelInfoContainer : ScriptableObject
    {
        [SerializeField] private List<LevelInfo> _levelsInfo;

        public int MaxLevelIndex => (_levelsInfo?.Count ?? 0) - 1;
        public LevelInfo[] LevelsInfo => _levelsInfo?.ToArray() ?? System.Array.Empty<LevelInfo>();

        public int GetLevelNumber(string id)
        {
            return _levelsInfo?.FindIndex(level => level != null && level.LevelId == id) ?? -1;
        }
        public LevelInfo GetLevelInfo(string id)
        {
            return string.IsNullOrEmpty(id) ? null : _levelsInfo?.Find(level => level?.LevelId == id);
        }
        public LevelInfo GetLevelInfo(int id)
        {
            if (id < 0 || MaxLevelIndex < id)
                return null;
            return _levelsInfo[id];
        }
    }
}
