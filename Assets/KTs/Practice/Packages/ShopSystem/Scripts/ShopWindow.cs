using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StrangeGame.Shop
{
    public sealed class ShopWindow : MonoBehaviour
    {
        [SerializeField] private Transform _content;
        [SerializeField] private ShopItemView _itemPrefab;
        [SerializeField] private Button _closeButton;
        [SerializeField] private TMP_Text _statusText;
        [SerializeField] private ScrollRect _scrollRect;

        private bool _isInitialized;

        public event Action<ShopItemDefinition> PurchaseRequested;
        public event Action CloseRequested;

        public void Initialize(IReadOnlyList<ShopItemDefinition> items)
        {
            foreach (ShopItemDefinition item in items)
            {
               
                ShopItemView view = Instantiate(_itemPrefab, _content);

                view.gameObject.SetActive(true);
                view.Bind(item, OnPurchaseRequested);
            }
            _closeButton.onClick.AddListener(OnCloseClicked);
            _isInitialized = true;
        }

        public void Show()
        {
            gameObject.SetActive(true);
            _statusText.text = string.Empty;

            Canvas.ForceUpdateCanvases();
            _scrollRect.verticalNormalizedPosition = 1f;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void ShowResult(PurchaseResult result)
        {
            switch (result)
            {
                case PurchaseResult.Success:
                    _statusText.text = "Предмет куплен!";
                    break;

                case PurchaseResult.NotEnoughResources:
                    _statusText.text = "Недостаточно ресурсов.";
                    break;

                case PurchaseResult.InventoryFull:
                    _statusText.text = "В инвентаре нет места.";
                    break;

                default:
                    _statusText.text = "Товар недоступен.";
                    break;
            }
        }

        private void OnPurchaseRequested(ShopItemDefinition item)
        {
            PurchaseRequested?.Invoke(item);
        }

        private void OnCloseClicked()
        {
            CloseRequested?.Invoke();
        }

        private void OnDestroy()
        {
            _closeButton.onClick.RemoveListener(OnCloseClicked);
        }
    }
}