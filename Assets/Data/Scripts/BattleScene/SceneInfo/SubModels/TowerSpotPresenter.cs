using System;
using Levels.Info;
using Levels.Managers;
using UnityEngine;
using Zenject;

namespace Levels.Game.Sub
{
    public class TowerSpotPresenter : IDisposable
    {
        private readonly TowerSpotModel _spot;
        private readonly SpotBuildSubView.Factory _buildFactory;
        private readonly SpotBuildingSubUpgradeView.Factory _upgradeFactory;
        private readonly BattleManager _battle;

        private TowerSpotView _view;
        private SpotBuildSubView _build;
        private SpotBuildingSubUpgradeView _upgrade;

        public TowerSpotPresenter(TowerSpotModel spot, SpotBuildSubView.Factory buildFactory,
            SpotBuildingSubUpgradeView.Factory upgradeFactory, BattleManager battle)
        {
            _spot = spot;
            _buildFactory = buildFactory;
            _upgradeFactory = upgradeFactory;
            _battle = battle;
        }

        public void Init(TowerSpotView view)
        {
            _view = view;
            _view.OnClick += Open;
            _view.OnDestroyed += Dispose;
            _battle.OnBattleWin += Dismiss;
            _battle.OnBattleLose += Dismiss;
        }

        private void Open(Vector3 position)
        {
            if (!_battle.CanManageTowers || _build != null || _upgrade != null)
                return;

            if (_spot.Tower == null)
            {
                _build = _buildFactory.Create();
                _build.transform.position = position;
                _build.OnTryBuyBase += () => _battle.TryBuild(_spot, position, BulletType.Base);
                _build.OnTryBuyWater += () => _battle.TryBuild(_spot, position, BulletType.Water);
                _build.OnTryBuyFire += () => _battle.TryBuild(_spot, position, BulletType.Fire);
                _build.OnClose += Close;
            }
            else
            {
                _upgrade = _upgradeFactory.Create();
                _upgrade.transform.position = position;
                _upgrade.OnUpgradeButtonClick += () => _battle.TryUpgrade(_spot);
                _upgrade.OnSellButtonClick += () => _battle.TrySell(_spot);
                _upgrade.OnClose += Close;
            }

            _battle.Wallet.OnCoinsValueChanged += Refresh;
            Refresh();
        }

        private void Refresh()
        {
            if (_build != null)
            {
                var basePrice = _battle.GetBuildPrice(BulletType.Base);
                var waterPrice = _battle.GetBuildPrice(BulletType.Water);
                var firePrice = _battle.GetBuildPrice(BulletType.Fire);
                _build.SetBasePrice(basePrice);
                _build.SetWaterPrice(waterPrice);
                _build.SetFirePrice(firePrice);
                _build.SetBaseButtonInteraction(basePrice.HasValue && _battle.Wallet.CheckEnough(basePrice.Value));
                _build.SetWaterButtonInteraction(waterPrice.HasValue && _battle.Wallet.CheckEnough(waterPrice.Value));
                _build.SetFireButtonInteraction(firePrice.HasValue && _battle.Wallet.CheckEnough(firePrice.Value));
            }

            if (_upgrade != null && _spot.Tower != null)
            {
                _upgrade.SetUpgradeButtonInteractable(_battle.CanUpgrade(_spot));
                _upgrade.DisableUpgradeButton(!_spot.Tower.IsMaxLevel);
                _upgrade.SetPrice(_spot.Tower.UpgradePrice);
            }
        }

        private void Close()
        {
            _battle.Wallet.OnCoinsValueChanged -= Refresh;
            _build = null;
            _upgrade = null;
        }

        private void Dismiss()
        {
            if (_build != null)
            {
                _build.OnClose -= Close;
                UnityEngine.Object.Destroy(_build.gameObject);
            }
            if (_upgrade != null)
            {
                _upgrade.OnClose -= Close;
                UnityEngine.Object.Destroy(_upgrade.gameObject);
            }
            Close();
        }

        public void Dispose()
        {
            _view.OnClick -= Open;
            _view.OnDestroyed -= Dispose;
            _battle.OnBattleWin -= Dismiss;
            _battle.OnBattleLose -= Dismiss;
            Dismiss();
        }

        public class Factory : PlaceholderFactory<TowerSpotPresenter> { }
    }
}
