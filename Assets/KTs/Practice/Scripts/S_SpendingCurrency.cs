using System;
using Сurrency;

public static class S_SpendingCurrency
{
    public static void Init(WalletManager walletManager)
    {
        // Kept for backwards compatibility. The wallet is resolved automatically through WalletManager.Instance.
    }

    public static void AddCurrency(TypeCurrency type, int amount)
    {
        WalletManager.Instance.AddCurrency(type, amount);
    }

    public static bool TrySpendCurrency(TypeCurrency type, int amount)
    {
        return WalletManager.Instance.TrySpendCurrency(type, amount);
    }

    public static int GetCurrency(TypeCurrency type)
    {
        return WalletManager.Instance.GetCurrency(type);
    }

    public static void Subscribe(TypeCurrency type, Action<int> handler)
    {
        WalletManager.Instance.Subscribe(type, handler);
    }

    public static void Unsubscribe(TypeCurrency type, Action<int> handler)
    {
        if (WalletManager.Existing != null)
            WalletManager.Existing.Unsubscribe(type, handler);
    }

    public static void ApplyCurrencyView(CurrencyView currency)
    {
        WalletManager.Instance.ApplyCurrencyView(currency);
    }
}
