using System.Collections.Generic;
using Сurrency;
using UnityEngine;

namespace StrangeGame.Shop
{
    public sealed class DemoPurchaseGateway : MonoBehaviour, IPurchaseGateway
    {
        [SerializeField] private int _capacity = 20;

        private readonly Dictionary<string, int> _itemCounts = new Dictionary<string, int>();
        private int _occupiedUnits;

        public int GetBalance(string resourceId)
        {
            return TryGetCurrency(resourceId, out TypeCurrency currency)
                ? S_SpendingCurrency.GetCurrency(currency)
                : 0;
        }

        public int GetItemCount(string itemId)
        {
            return _itemCounts.TryGetValue(itemId, out int count) ? count : 0;
        }

        public PurchaseResult TryPurchase(ShopItemDefinition item)
        {
            if (item == null || !item.IsValid)
            {
                return PurchaseResult.InvalidItem;
            }

            IInventory inventory = InventoryBootstrap.CurrentInventory;

            if (inventory != null)
            {
                if (!inventory.CanAdd(item, 1))
                {
                    return PurchaseResult.InventoryFull;
                }
            }
            else if (_occupiedUnits >= Mathf.Max(1, _capacity))
            {
                return PurchaseResult.InventoryFull;
            }

            if (!TryGetCurrency(item.ResourceId, out TypeCurrency currency))
            {
                return PurchaseResult.InvalidItem;
            }

            if (!S_SpendingCurrency.TrySpendCurrency(currency, item.Price))
            {
                return PurchaseResult.NotEnoughResources;
            }

            if (inventory != null && !inventory.TryAdd(item, 1, out _))
            {
                S_SpendingCurrency.AddCurrency(currency, item.Price);
                return PurchaseResult.InventoryFull;
            }

            int itemCount = GetItemCount(item.Id);

            _itemCounts[item.Id] = itemCount + 1;
            _occupiedUnits++;

            Debug.Log($"Куплено {item.DisplayName}. " + $"Количество: {_itemCounts[item.Id]}. " + $"Остаток {item.ResourceId}: " + $"{S_SpendingCurrency.GetCurrency(currency)}", this);

            return PurchaseResult.Success;
        }

        private static bool TryGetCurrency(string resourceId, out TypeCurrency currency)
        {
            switch ((resourceId ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "gold":
                    currency = TypeCurrency.Gold;
                    return true;

                case "diamond":
                case "diamonds":
                    currency = TypeCurrency.Diamond;
                    return true;

                default:
                    currency = default;
                    return false;
            }
        }
    }
}
