using System;
using Game.Core;
using Levels.Managers;
using Zenject;
using Levels.Info;
using Sounds;

namespace Levels.Game
{

    public class BattleResultPresenter : IDisposable
    {
        private BattleManager _manager;
        private BattleResultView _view;
        private LoadingScreenPresenter _loading;
        private LevelInfoContainer _levelContainer;
        private LevelSceneInfo _sceneInfo;
        private SoundPlayer _soundPlayer;

        [Inject]
        public void Init(BattleManager manger, BattleResultView view, LoadingScreenPresenter loading, LevelInfoContainer levelContainer, LevelSceneInfo sceneInfo, SoundPlayer soundPlayer)
        {
            _manager = manger;
            _view = view;
            _loading = loading;
            _levelContainer = levelContainer;
            _sceneInfo = sceneInfo;
            _soundPlayer = soundPlayer;

            Subscribe();
            _view.gameObject.SetActive(false);
        }

        private void Subscribe()
        {
            _manager.OnBattleWin += SetWin;
            _manager.OnBattleLose += SetLose;
            _view.OnHomeButtonClick += LoadHome;
            _view.OnNextButtonClick += NextMission;
        }

        private void NextMission()
        {
            var level = _levelContainer.GetLevelInfo(_levelContainer.GetLevelNumber(_sceneInfo.LevelId) + 1);
            if (level == null || string.IsNullOrEmpty(level.LevelId))
                return;

            _loading.LoadBattleScene(level.LevelId);
            _soundPlayer.PlayClickSound();
        }

        private void LoadHome()
        { 
            _soundPlayer.PlayClickSound();
            _loading.LoadBaseScene();
        }


        private void SetLose()
        {
            _soundPlayer.PlayLoseSound();
            _view.gameObject.SetActive(true);
            _view.SetResults(false);
        }

        private void SetWin()
        {
            _soundPlayer.PlayWinSound();
            var next = _levelContainer.GetLevelInfo(_levelContainer.GetLevelNumber(_sceneInfo.LevelId) + 1);
            if (next == null || string.IsNullOrEmpty(next.LevelId))
                _view.DisableNextMissionButton();

            _view.gameObject.SetActive(true);
            _view.SetResults(true);
        }

        public void Dispose()
        {
            _manager.OnBattleWin -= SetWin;
            _manager.OnBattleLose -= SetLose;
            _view.OnHomeButtonClick -= LoadHome;
            _view.OnNextButtonClick -= NextMission;
        }
    }
}
