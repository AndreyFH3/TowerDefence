using Game.Core;
using Levels.Info;
using Menu.LevelSelect;
using PlayerData;
using Sounds;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using Zenject;

namespace Menu
{
    public class MenuModel 
    {
        private LevelSelectionPresenter _levelSelectionPresenter;
        private CompanyProgress _progress;
        private LevelInfoContainer _info;
        private LoadingScreenPresenter _loadingPresenter;
        private SoundPlayer _soundPlayer;

        [Inject]
        public void Init(LevelSelectionPresenter presenter, CompanyProgress progress, LevelInfoContainer info, LoadingScreenPresenter loadingPresenter, SoundPlayer soundPlayer)
        {
            _loadingPresenter = loadingPresenter;
            _levelSelectionPresenter = presenter;
            _progress = progress;
            _info = info;
            _soundPlayer = soundPlayer;
            _soundPlayer.PlayMainSceneMusic();
        }

        public void Continue()
        {
            var level = _progress.GetNextLevel(_info.LevelsInfo);
            if (level == null)
                return;
            _loadingPresenter.LoadBattleScene(level.LevelId);
            _soundPlayer.PlayClickSound();
        }

        public void OpenLevelSelect()
        {
            _soundPlayer.PlayClickSound();
            _levelSelectionPresenter.CreateWindow();
        }

        public void ExitGame()
        {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
            _soundPlayer.PlayClickSound();
#else
            _soundPlayer.PlayClickSound();
            Application.Quit();
#endif
        }
    }
}
