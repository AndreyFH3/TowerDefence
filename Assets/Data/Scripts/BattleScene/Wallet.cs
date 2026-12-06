using System;
using Levels;
using Levels.Info;
using UnityEngine;

public class Wallet
{
    public event Action OnCoinsValueChanged;

    public int Coins { get; private set; }

    public Wallet(LevelInfoContainer levels, LevelSceneInfo info)
    {
        Coins = Mathf.Max(0, levels.GetLevelInfo(info.LevelId)?.CoinsDefault ?? 0);
    }

    public bool CheckEnough(int value) => value >= 0 && value <= Coins;

    internal bool TryDebit(int value)
    {
        if (!CheckEnough(value))
            return false;

        Coins -= value;
        return true;
    }

    internal void NotifyBalanceChanged() => OnCoinsValueChanged?.Invoke();

    public void AddCoins(int value)
    {
        if (value < 0)
            return;

        Coins = (int)Math.Min(int.MaxValue, (long)Coins + value);
        NotifyBalanceChanged();
    }
}
