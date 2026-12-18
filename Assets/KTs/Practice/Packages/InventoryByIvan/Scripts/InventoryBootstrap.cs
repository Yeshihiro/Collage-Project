using UnityEngine;

public class InventoryBootstrap : MonoBehaviour
{
    [SerializeField] private int _inventoryCapacity = 18;
    [SerializeField] private InventoryView _inventoryView;
    [SerializeField] private SOData_ItemDefinition _testItem;

    private Inventory _inventory;

    private void Start()
    {
        _inventory = new(_inventoryCapacity);
        _inventoryView.Initialize(_inventory);

        if (_testItem != null)
            _inventory.TryAdd(_testItem, 10, out _);
    }
}