using System;
using Levels.Managers;
using Sounds;
using UnityEngine;

namespace Levels.Game
{
    public class BattleUIPresenter : IDisposable
    {
        private readonly BattleUIView _view;
        private readonly BattleManager _battle;
        private readonly SoundPlayer _sound;

        public BattleUIPresenter(BattleUIView view, BattleManager battle, SoundPlayer sound)
        {
            _view = view;
            _battle = battle;
            _sound = sound;

            _battle.OnMainTowerDamaged += SetHealth;
            _battle.OnWaveStarted += RefreshWave;
            _battle.OnWaveFinished += RefreshWave;
            _view.OnStartButtonPress += StartWave;
            _view.OnPauseButtonPress += Pause;
            _battle.Wallet.OnCoinsValueChanged += RefreshCoins;

            SetHealth(_battle.Health);
            RefreshWave();
            RefreshCoins();
        }

        private void Pause()
        {
            _battle.Pause();
            _sound.PlayClickSound();
        }

        private void StartWave()
        {
            if (_battle.StartWave())
                _sound.PlayClickSound();
        }

        private void RefreshCoins() => _view.SetCoins(_battle.Wallet.Coins);

        private void SetHealth(float value) => _view.SetHealthInfo(Mathf.RoundToInt(value).ToString());

        private void RefreshWave()
        {
            var (current, total) = _battle.GetWavesInfo();
            _view.SetWaveInfo($"{current}/{total}");
            _view.SetStartButtonState(_battle.CanStartWave);
        }

        public void Dispose()
        {
            _battle.OnMainTowerDamaged -= SetHealth;
            _battle.OnWaveStarted -= RefreshWave;
            _battle.OnWaveFinished -= RefreshWave;
            _view.OnStartButtonPress -= StartWave;
            _view.OnPauseButtonPress -= Pause;
            _battle.Wallet.OnCoinsValueChanged -= RefreshCoins;
        }
    }
}
