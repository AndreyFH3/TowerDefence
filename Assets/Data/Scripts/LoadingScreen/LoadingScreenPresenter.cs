using System;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Game.Core
{
    public class LoadingScreenPresenter : IDisposable
    {
        private LoadingScreenView _view;
        private LoadingScreenModel _model;

        [Inject]
        public void Init(LoadingScreenView view, LoadingScreenModel model)
        {
            _view = view;
            _model = model;

            _model.OnSceneLoadStart += EnableView;
            _model.OnSceneLoadFinish += DisableView;
            _model.OnSceneLoad += SetValue;
        }

        public void SetValue(float value)
        {
            _view.SetLoadingValue(value);
        } 
        public void Dispose() 
        {
            _model.OnSceneLoadStart -= EnableView;
            _model.OnSceneLoadFinish -= DisableView;
            _model.OnSceneLoad -= SetValue;

            _view = null;
            _model = null;
        }

        private void DisableView()
        {
            _view.Disable();
        }

        private void EnableView()
        {
            _view.Enable();
        }

        public void LoadBaseScene()
        {
            _model.LoadBaseSceneAsync().Forget();
        }

        public UniTask<bool> LoadBootstrap()
        {
            return _model.LoadBootstrapSceneAsync();
        }

        public void LoadBattleScene(string levelId)
        {
            _model.LoadBattleSceneAsync(levelId).Forget();
        }
    }
}
