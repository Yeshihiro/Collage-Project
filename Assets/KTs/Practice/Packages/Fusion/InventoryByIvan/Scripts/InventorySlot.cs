using System;
using UnityEngine;

[Serializable]
public class InventorySlot : IInventorySlot
{
    public int Index { get; } // ?
    public IItemDefinition Item { get; private set; }
    public int Amount { get; private set; }
    public bool IsEmpty => Item == null || Amount <= 0;

    public InventorySlot(int index) => Index = index;

    public void Set(IItemDefinition item, int amount)
    {
        Item = amount > 0 ? item : null;
        Amount = Mathf.Max(0, amount);
    }

    public void Clear()
    {
        Item = null;
        Amount = 0;
    }
}
