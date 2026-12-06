using Levels.Enemies;
using Levels.Info;
using UnityEngine;
using Zenject;

namespace Levels.Spawner
{
    public class EnemyFabric
    {
        private readonly DiContainer _container;

        public EnemyFabric(DiContainer container)
        {
            _container = container;
        }

        public EnemyView Create(EnemyData data, Vector3 position)
        {
            var view = _container.ResolveId<EnemyView>(data.EnemyType.ToString());
            view.SetPosition(position);
            view.SetHealth(1);
            view.SetWalkingAnimation();
            return view;
        }

        public bool HasView(EnemyType type) => _container.HasBindingId<EnemyView>(type.ToString());
    }
}
