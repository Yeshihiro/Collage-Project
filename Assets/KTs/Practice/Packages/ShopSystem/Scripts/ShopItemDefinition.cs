using UnityEngine;

namespace StrangeGame.Shop
{
    [CreateAssetMenu(fileName = "ShopItem", menuName = "Strange Game/Shop/Item")]
    public sealed class ShopItemDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private string _description;
        [SerializeField] private Sprite _icon;

        [SerializeField] private string _resourceId = "gold";
        [SerializeField] private int _price;

        public string Id => _id;
        public string DisplayName => _displayName;
        public string Description => _description;
        public Sprite Icon => _icon;
        public string ResourceId => _resourceId;
        public int Price => _price;

        public bool IsValid => !string.IsNullOrWhiteSpace(_id) && !string.IsNullOrWhiteSpace(_displayName) && !string.IsNullOrWhiteSpace(_resourceId) && _icon != null && _price >= 0;
    }
}