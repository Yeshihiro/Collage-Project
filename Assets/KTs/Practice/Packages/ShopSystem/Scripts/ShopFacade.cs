using System;
using UnityEngine;

namespace StrangeGame.Shop
{
    public sealed class ShopFacade : MonoBehaviour
    {
        [SerializeField] private ShopCatalog _catalog;
        [SerializeField] private ShopWindow _window;

        [SerializeField] private MonoBehaviour _purchaseGatewayComponent;

        private ShopService _service;

        public bool IsOpen { get; private set; }
        public event Action<bool> OpenStateChanged;

        private void Awake()
        {
            if (_catalog == null || _window == null ||_purchaseGatewayComponent == null)
            {
                enabled = false;
                return;
            }

            if (!(_purchaseGatewayComponent is IPurchaseGateway purchaseGateway))
            {
                _window.Hide();
                enabled = false;
                return;
            }

            _service = new ShopService(_catalog, purchaseGateway);

            _window.Initialize(_catalog.Items);

            _window.PurchaseRequested += OnPurchaseRequested;
            _window.CloseRequested += Close;

            _window.Hide();
        }

        public void Open()
        {
            IsOpen = true;
            _window.Show();

            OpenStateChanged?.Invoke(true);
        }

        public void Close()
        {
            IsOpen = false;
            _window.Hide();

            OpenStateChanged?.Invoke(false);
        }

        private void OnPurchaseRequested(ShopItemDefinition item)
        {
            PurchaseResult result = _service.TryPurchase(item);
            _window.ShowResult(result);
        }

        private void OnDestroy()
        {
            _window.PurchaseRequested -= OnPurchaseRequested;
            _window.CloseRequested -= Close;
        }
    }
}