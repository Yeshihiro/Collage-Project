using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

namespace StrangeGame.Shop
{
    public sealed class DemoPurchaseGateway : MonoBehaviour, IPurchaseGateway
    {
        [Serializable]
        private sealed class StartingBalance
        {
            [SerializeField] private string _resourceId = "gold";
            [SerializeField] private int _amount = 100;

            public string ResourceId => _resourceId;
            public int Amount => _amount;
        }

        [SerializeField] private List<StartingBalance> _startingBalances = new List<StartingBalance>();
        [SerializeField] private int _capacity = 20;

        private readonly Dictionary<string, int> _balances =new Dictionary<string, int>();
        private readonly Dictionary<string, int> _itemCounts =new Dictionary<string, int>();

        private bool _isInitialized;
        private int _occupiedUnits;

        public int GetBalance(string resourceId)
        {
            EnsureInitialized();
            return _balances.TryGetValue(resourceId, out int amount) ? amount : 0;
        }

        public int GetItemCount(string itemId)
        {
            return _itemCounts.TryGetValue(itemId, out int count) ? count : 0;
        }

        public PurchaseResult TryPurchase(ShopItemDefinition item)
        {
            EnsureInitialized();

            if (item == null || !item.IsValid)
            {
                return PurchaseResult.InvalidItem;
            }

            if (_occupiedUnits >= Mathf.Max(1, _capacity))
            {
                return PurchaseResult.InventoryFull;
            }

            int balance = GetBalance(item.ResourceId);

            if (balance < item.Price)
            {
                return PurchaseResult.NotEnoughResources;
            }

            int itemCount = GetItemCount(item.Id);

            _balances[item.ResourceId] = balance - item.Price;
            _itemCounts[item.Id] = itemCount + 1;
            _occupiedUnits++;

            Debug.Log($"Куплен {item.DisplayName}. " + $"Количество: {_itemCounts[item.Id]}. " + $"Остаток {item.ResourceId}: " + $"{_balances[item.ResourceId]}", this);

            return PurchaseResult.Success;
        }

        private void EnsureInitialized()
        {
            foreach (StartingBalance entry in _startingBalances)
            {
                _balances[entry.ResourceId] = Mathf.Max(0, entry.Amount);
            }

            _isInitialized = true;
        }
    }
}