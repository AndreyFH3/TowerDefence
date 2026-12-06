using System.Collections.Generic;
using Core;
using Levels.Info;
using UnityEngine;

namespace PlayerData
{
    [System.Serializable]
    public class CompanyProgress
    {
        [SerializeField] private List<string> _passedIds = new();

        public void SetPassed(string id) 
        {
            if (!string.IsNullOrEmpty(id) && !CheckPassed(id))
            {
                _passedIds ??= new();
                _passedIds.Add(id);
                new SaveSystem().Save(this, "COMPANY_PROGRESS");
            }
        }

        public bool CheckPassed(string id)
        {
            return _passedIds?.Contains(id) ?? false;
        }

        public LevelInfo GetNextLevel(IEnumerable<LevelInfo> levels)
        {
            foreach (var level in levels)
            {
                if (level != null && !string.IsNullOrEmpty(level.LevelId) && !CheckPassed(level.LevelId))
                    return level;
            }

            return null;
        }

        public bool IsUnlocked(LevelInfo level, LevelInfo nextLevel)
        {
            return level != null && !string.IsNullOrEmpty(level.LevelId) &&
                (level == nextLevel || CheckPassed(level.LevelId));
        }
    }
}
