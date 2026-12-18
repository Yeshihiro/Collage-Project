using UnityEngine;
using System.Collections.Generic;

namespace StrangeGame.Shop
{
    [CreateAssetMenu(fileName = "ShopCatalog", menuName = "Strange Game/Shop/Catalog")]
    public sealed class ShopCatalog : ScriptableObject
    {
        [SerializeField] private List<ShopItemDefinition> _items = new List<ShopItemDefinition>();

        public IReadOnlyList<ShopItemDefinition> Items => _items.AsReadOnly();

        public bool Contains(ShopItemDefinition item)
        {
            return item != null && _items.Contains(item);
        }
    }
}