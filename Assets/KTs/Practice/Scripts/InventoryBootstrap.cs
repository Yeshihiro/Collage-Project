using UnityEngine;

public class InventoryBootstrap : MonoBehaviour
{
    public static InventoryBootstrap Instance { get; private set; }

    [SerializeField] private int _inventoryCapacity = 18;
    [SerializeField] private InventoryView _inventoryView;

    private Inventory _inventory;
    
    public static Inventory CurrentInventory
    {
        get
        {
            if (Instance == null)
                Instance = FindAnyObjectByType<InventoryBootstrap>();

            return Instance != null ? Instance._inventory : null;
        }
    }

    private void Awake()
    {
        Instance = this;
        _inventory = new Inventory(Mathf.Max(1, _inventoryCapacity));
    }

    private void Start()
    {
        if (_inventoryView != null)
            _inventoryView.Initialize(_inventory);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
