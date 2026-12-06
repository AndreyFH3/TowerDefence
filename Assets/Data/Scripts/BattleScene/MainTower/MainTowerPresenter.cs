using Levels.Info;
using Zenject;

namespace Levels.Tower
{
    public class MainTowerPresenter
    {
        private MainTowerModel _model;
        private MainTowerView _view;
        [Inject]
        public void Init(MainTowerModel model, MainTowerView view, LevelInfoContainer infoContainer, LevelSceneInfo info)
        {
            _model = model;
            _view = view;

            Subscribe();

            var points = infoContainer.GetLevelInfo(info.LevelId)?.Points;
            if (points is { Count: > 0 })
                _view.transform.position = points[points.Count - 1];
        }

        private void Subscribe()
        {
            _model.OnDie += UnSubscribe;
            _model.OnDie += _view.Die;
            _model.OnDamaged += _view.SetDamaged;
        }

        private void UnSubscribe()
        {
            _model.OnDie -= UnSubscribe;
            _model.OnDie -= _view.Die;
            _model.OnDamaged -= _view.SetDamaged;
        }
    }
}
