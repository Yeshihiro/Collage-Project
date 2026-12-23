using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : IInventory
{
    private readonly List<InventorySlot> _slots;

    public int Capacity => _slots.Count;
    public IReadOnlyList<IInventorySlot> Slots => _slots;
    public event Action OnChanged;

    public Inventory(int capacity)
    {
        _slots = new List<InventorySlot>(capacity);
        for (int i = 0; i < capacity; i++)
            _slots.Add(new InventorySlot(i));
    }

    private bool IsValidIndex(int index) => index >= 0 && index < _slots.Count;

    public bool CanAdd(IItemDefinition item, int amount)
    {
        if (item == null || amount <= 0) return false;

        int remaining = amount;

        if (item.IsStackable)
        {
            foreach (var slot in _slots)
            {
                if (!slot.IsEmpty && slot.Item.ID == item.ID && slot.Amount < item.MaxStackSize)
                {
                    remaining -= item.MaxStackSize - slot.Amount;
                    if (remaining <= 0) return true;
                }
            }
        }

        foreach (var slot in _slots)
        {
            if (slot.IsEmpty)
            {
                remaining -= item.MaxStackSize;
                if (remaining <= 0) return true;
            }
        }

        return false;
    }

    public bool TryAdd(IItemDefinition item, int amount, out int remaining)
    {
        remaining = amount;

        // is could stack
        if (item == null || amount <= 0) return false;

        if (item.IsStackable)
        {
            foreach (var slot in _slots)
            {
                // not empty + same ID + enough space
                if (!slot.IsEmpty && slot.Item.ID == item.ID && slot.Amount < item.MaxStackSize)
                {
                    int space = item.MaxStackSize - slot.Amount;
                    int toAdd = Mathf.Min(space, remaining);
                    slot.Set(item, slot.Amount + toAdd);
                    remaining -= toAdd;
                    if (remaining == 0) break;
                }
            }
        }

        // for empty slots
        if (remaining > 0)
        {
            foreach (var slot in _slots)
            {
                if (slot.IsEmpty)
                {
                    int toAdd = Mathf.Min(item.MaxStackSize, remaining);
                    slot.Set(item, toAdd);
                    remaining -= toAdd;
                    if (remaining == 0) break;
                }
            }
        }

        if (remaining != amount)
            OnChanged?.Invoke();

        return remaining == 0;
    }

    public bool TryRemoveAt(int slotIndex, int amount)
    {
        if (!IsValidIndex(slotIndex) || amount <= 0) return false;

        var slot = _slots[slotIndex];
        if (slot.IsEmpty || slot.Amount < amount) return false;

        int leftover = slot.Amount - amount; // остаток
        if (leftover == 0)
            slot.Clear();
        else
            slot.Set(slot.Item, leftover);

        OnChanged?.Invoke();
        return true;
    }

    public bool TryMoveOrSwap(int fromIndex, int toIndex)
    {
        if (!IsValidIndex(fromIndex) || !IsValidIndex(toIndex) || fromIndex == toIndex) return false;

        var from = _slots[fromIndex];
        var to = _slots[toIndex];
        if (from.IsEmpty) 
            return false;

        // if slot not empty + same ID + is stackable (useless?) + amount inside less maxStackSize
        if (!to.IsEmpty && to.Item.ID == from.Item.ID && to.Item.IsStackable && to.Item.IsStackable && to.Amount < to.Item.MaxStackSize)
        {
            int space = to.Item.MaxStackSize - to.Amount;
            int transfer = Mathf.Min(space, from.Amount);
            to.Set(to.Item, to.Amount + transfer);

            int fromLeft = from.Amount - transfer;
            if (fromLeft == 0)
                from.Clear();
            else
                from.Set(from.Item, fromLeft);
        }
        else
        {
            // swap
            var tempItem = to.Item;
            int tempAmount = to.Amount;
            to.Set(from.Item, from.Amount);
            from.Set(tempItem, tempAmount);
        }

        OnChanged?.Invoke();
        return true;
    }
}
