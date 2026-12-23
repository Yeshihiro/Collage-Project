using System;
using System.Collections.Generic;
using Сurrency;
using UnityEngine;

public class WalletManager : MonoBehaviour
{
    private static WalletManager _instance;

    public static WalletManager Existing => _instance;

    public static WalletManager Instance
    {
        get
        {
            if (_instance != null)
                return _instance;

            _instance = FindAnyObjectByType<WalletManager>();

            if (_instance == null)
            {
                GameObject walletObject = new GameObject(nameof(WalletManager));
                _instance = walletObject.AddComponent<WalletManager>();
            }

            return _instance;
        }
    }

    private Dictionary<TypeCurrency, CurrencyModel> _currencyHolders;

    public void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        InitCurrencyHolders();
    }

    private void InitCurrencyHolders()
    {
        _currencyHolders = new Dictionary<TypeCurrency, CurrencyModel>
        {
            { TypeCurrency.Gold, new CurrencyModel(PlayerPrefs.GetInt("Gold", 0)) },
            { TypeCurrency.Diamond, new CurrencyModel(PlayerPrefs.GetInt("Diamond", 0)) }
        };
    }

    public void ApplyCurrencyView(CurrencyView currency)
    {
        if (currency == null)
            return;

        Subscribe(currency.Type, currency.ChangeValue);
    }

    public int GetCurrency(TypeCurrency type)
    {
        return _currencyHolders[type].Value;
    }

    public void Subscribe(TypeCurrency type, Action<int> handler)
    {
        if (handler == null)
            return;

        CurrencyModel model = _currencyHolders[type];
        model.OnChange += handler;
        handler(model.Value);
    }

    public void Unsubscribe(TypeCurrency type, Action<int> handler)
    {
        if (handler == null)
            return;

        _currencyHolders[type].OnChange -= handler;
    }

    public void AddCurrency(TypeCurrency type, int amount)
    {
        if (amount == 0)
            return;

        if (amount < 0)
        {
            TrySpendCurrency(type, -amount);
            return;
        }

        _currencyHolders[type].AddValue(amount);
        SaveCurrency(type);
    }

    public bool TrySpendCurrency(TypeCurrency type, int amount)
    {
        if (amount < 0)
            return false;

        if (!_currencyHolders[type].TrySpend(amount))
            return false;

        SaveCurrency(type);
        return true;
    }

    private void SaveCurrency(TypeCurrency type)
    {
        string key = type == TypeCurrency.Gold ? "Gold" : "Diamond";
        PlayerPrefs.SetInt(key, _currencyHolders[type].Value);
    }

    private void SaveAllCurrencies()
    {
        if (_currencyHolders == null)
            return;

        SaveCurrency(TypeCurrency.Gold);
        SaveCurrency(TypeCurrency.Diamond);
    }

    private void OnApplicationQuit()
    {
        SaveAllCurrencies();
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        SaveAllCurrencies();
        PlayerPrefs.Save();

        if (_instance == this)
            _instance = null;
    }
}
