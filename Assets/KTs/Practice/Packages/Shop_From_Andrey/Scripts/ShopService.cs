using System;
using UnityEngine;

namespace StrangeGame.Shop
{
    public sealed class ShopService : MonoBehaviour
    {
        private readonly ShopCatalog _catalog;
        private readonly IPurchaseGateway _purchaseGateway;

        public ShopService(ShopCatalog catalog, IPurchaseGateway purchaseGateway)
        {
            _catalog = catalog;
            _purchaseGateway = purchaseGateway;
        }

        public PurchaseResult TryPurchase(ShopItemDefinition item)
        {
            return _purchaseGateway.TryPurchase(item);
        }
    }
}