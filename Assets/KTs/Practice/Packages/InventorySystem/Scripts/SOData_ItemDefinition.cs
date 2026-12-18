using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item Definition")]
public class SOData_ItemDefinition : ScriptableObject, IItemDefinition
{
    [SerializeField] private string _id;
    [SerializeField] private string _displayName;
    [SerializeField] private Sprite _icon;
    [SerializeField] private int _maxStackSize;

    public string ID => _id;
    public string DisplayName => _displayName;
    public Sprite Icon => _icon;
    public int MaxStackSize => Mathf.Max(1, _maxStackSize);
    public bool IsStackable => MaxStackSize > 1;
}
