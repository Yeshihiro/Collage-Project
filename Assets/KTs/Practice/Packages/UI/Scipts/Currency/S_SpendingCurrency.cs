using Сurrency;

public static class S_SpendingCurrency
{
    private static WalletManager _walletManager;

    public static void Init(WalletManager walletManager)
    {
        _walletManager = walletManager;
    }
    
    public static void AddCurrency(TypeCurrency type, int amount)
    {
        _walletManager.AddCurrency(type, amount);
    }

    public static bool TrySpendCurrency(TypeCurrency type, int amount)
    {
        return _walletManager.TrySpendCurrency(type, amount);
    }

    public static void ApplyCurrencyView(CurrencyView currency)
    {
        _walletManager.ApplyCurrencyView(currency);
    }
}
