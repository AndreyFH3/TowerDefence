using Levels.Tower;
using Zenject;

namespace Levels.Spawner
{
    public class TowerFactory
    {
        private readonly DiContainer _container;

        public TowerFactory(DiContainer container)
        {
            _container = container;
        }

        public TowerView Create(TowerModel tower)
        {
            var view = _container.TryResolveId<TowerView>(tower.AttackType.ToString());
            if (view == null)
                return null;

            view.SetPosition(tower.Position);
            view.SetLevel(tower.Level);
            view.UpdateSpriteRenderer(tower.Sprite);
            view.SetAttackType(tower.AttackType);
            return view;
        }

        public bool HasView(Levels.Info.BulletType type) => _container.HasBindingId<TowerView>(type.ToString());
    }
}
