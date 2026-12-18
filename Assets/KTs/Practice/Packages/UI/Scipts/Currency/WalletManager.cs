using System.Collections.Generic;
using Сurrency;
using UnityEngine;

public class WalletManager : MonoBehaviour
{
    private Dictionary<TypeCurrency, CurrencyModel> _currencyHolders;

    public void Awake()
    {
        InitCurrencyHolders();
        S_SpendingCurrency.Init(this);
    }

    private void InitCurrencyHolders()
    {
        _currencyHolders = new Dictionary<TypeCurrency, CurrencyModel>();
        
        _currencyHolders.Add(
            TypeCurrency.Gold, 
            new CurrencyModel(PlayerPrefs.GetInt("Gold",0))
            );
        
        _currencyHolders.Add(
            TypeCurrency.Diamond, 
            new CurrencyModel(PlayerPrefs.GetInt("Diamond",0))
            );
    }
    

    public void ApplyCurrencyView(CurrencyView currency)
    {
        _currencyHolders[currency.Type].OnChange += currency.ChangeValue;
        currency.ChangeValue(_currencyHolders[currency.Type].Value);
    }

    public void AddCurrency(TypeCurrency type, int amount)
    {
        _currencyHolders[type].AddValue(amount);
    }

    public bool TrySpendCurrency(TypeCurrency type, int amount)
    {
        return _currencyHolders[type].TrySpend(amount);
    }

    private void OnDestroy()
    {
        PlayerPrefs.SetInt("Gold", _currencyHolders[TypeCurrency.Gold].Value);
        PlayerPrefs.SetInt("Diamond", _currencyHolders[TypeCurrency.Diamond].Value);
        PlayerPrefs.Save();
    }

}
