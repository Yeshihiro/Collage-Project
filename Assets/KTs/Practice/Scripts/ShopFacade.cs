using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StrangeGame.Shop
{
    public sealed class ShopFacade : MonoBehaviour
    {
        [SerializeField] private ShopCatalog _catalog;
        [SerializeField] private ShopWindow _window;

        [SerializeField] private MonoBehaviour _purchaseGatewayComponent;

        private ShopService _service;

        public bool IsOpen { get; private set; }
        public ShopCatalog Catalog => _catalog;
        public event Action<bool> OpenStateChanged;
        public event Action<ShopItemDefinition> PurchaseCompleted;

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

            // Closing through the window's Close button must return control to the player,
            // just like clicking the dimmed background does.
            SimpleMouseLook mouseLook = FindAnyObjectByType<SimpleMouseLook>();
            if (mouseLook != null)
                mouseLook.Lock();

            PlayerInput playerInput = FindAnyObjectByType<PlayerInput>();
            if (playerInput != null && !playerInput.inputIsActive)
                playerInput.ActivateInput();

            OpenStateChanged?.Invoke(false);
        }

        private void OnPurchaseRequested(ShopItemDefinition item)
        {
            PurchaseResult result = _service.TryPurchase(item);
            _window.ShowResult(result);

            if (result == PurchaseResult.Success)
                PurchaseCompleted?.Invoke(item);
        }

        private void OnDestroy()
        {
            _window.PurchaseRequested -= OnPurchaseRequested;
            _window.CloseRequested -= Close;
        }
    }
}