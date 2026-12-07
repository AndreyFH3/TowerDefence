using System.Collections.Generic;
using Levels.Enemies;
using Levels.Game.Sub;
using UnityEngine;
using Zenject;

namespace Levels.Game
{

    public class BattleFieldView : MonoBehaviour
    {
        [SerializeField] private List<TowerSpotView> _spots;
        [SerializeField] private BattleGateView _gate;
        public BattleGateView Gate => _gate;
        public TowerSpotView[] Spots => _spots.ToArray();
        
        public class BattleFieldViewFabric : PlaceholderFactory<BattleFieldView>
        {

        }
    }
}
