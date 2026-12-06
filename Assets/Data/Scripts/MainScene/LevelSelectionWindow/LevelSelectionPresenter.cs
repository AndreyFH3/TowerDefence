using PlayerData;
using Sounds;
using UnityEngine;
using Zenject;

namespace Menu.LevelSelect
{
    public class LevelSelectionPresenter
    {
        private LevelSelectionView.Factory _viewFactory;
        private LevelSelectLevelInfo.Factory _viewInfoFactory;

        private LevelSelectionView _view;
        private LevelSelectionModel _model;
        private CompanyProgress _progress;
        private SoundPlayer _soundPlayer;


        [Inject]
        public void Init(LevelSelectionModel model, LevelSelectionView.Factory viewFactory, LevelSelectLevelInfo.Factory viewInfoFactory, CompanyProgress progress, SoundPlayer soundPlayer)
        {
            _model = model;
            _viewFactory = viewFactory;
            _viewInfoFactory = viewInfoFactory;
            _progress = progress;
            _soundPlayer = soundPlayer;
        }

        private void CreateLevelsInfo()
        {
            var levels = _model.GetLevelsInfo();
            var nextLevel = _progress.GetNextLevel(levels);
            foreach (var info in levels)
            {
                if (info == null || string.IsNullOrEmpty(info.LevelId))
                    continue;

                var instance = _viewInfoFactory.Create();
                if (!_progress.IsUnlocked(info, nextLevel))
                    instance.DisableClick();
                instance.SetData(info);
                instance.OnClick += () => { OnLevelSelect(info.LevelId); _soundPlayer.PlayClickSound(); };
                _view.SetParent(instance.transform);
            }
        }

        private void OnLevelSelect(string levelId)
        {
            _model.StartLevel(levelId);
        }

        public void CreateWindow()
        {
            if (_view != null)
                return;

            _view = _viewFactory.Create();
            _view.OnClose += _soundPlayer.PlayClickSound;
            CreateLevelsInfo();
        }

        public void Dispose() { }

    }
}
