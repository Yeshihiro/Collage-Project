using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StrangeGame.Shop
{
    public sealed class ShopItemView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private TMP_Text _priceText;
        [SerializeField] private Button _buyButton;

        private ShopItemDefinition _item;
        private Action<ShopItemDefinition> _purchaseRequested;

        public void Bind(ShopItemDefinition item, Action<ShopItemDefinition> purchaseRequested)
        {
            _item = item;
            _purchaseRequested = purchaseRequested;

            _nameText.text = item.DisplayName;
            _descriptionText.text = item.Description;
            _priceText.text = $"{item.Price} {item.ResourceId}";

            _buyButton.interactable = item.IsValid;

            _buyButton.onClick.RemoveListener(OnBuyClicked);
            _buyButton.onClick.AddListener(OnBuyClicked);
        }

        private void OnBuyClicked()
        {
            _purchaseRequested?.Invoke(_item);
        }

        private void OnDestroy()
        {
            _buyButton.onClick.RemoveListener(OnBuyClicked);
        }
    }
}