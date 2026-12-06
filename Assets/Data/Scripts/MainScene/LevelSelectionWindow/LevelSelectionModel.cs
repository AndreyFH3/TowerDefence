using Game.Core;
using Levels.Info;
using Zenject;

namespace Menu.LevelSelect
{
    public class LevelSelectionModel
    {
        private LevelInfoContainer _info;
        private LoadingScreenPresenter _loadingPresenter;

        [Inject]
        public void Init(LevelInfoContainer info, LoadingScreenPresenter loadingPresenter)
        {
            _info = info;
            _loadingPresenter = loadingPresenter;
        }

        public LevelInfo[] GetLevelsInfo()
        {
            return _info.LevelsInfo;
        }

        public void StartLevel(string levelId)
        {
            _loadingPresenter.LoadBattleScene(levelId);
        }
    }
}
