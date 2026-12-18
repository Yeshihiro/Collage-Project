public interface IInventorySlot
{
    int Index { get; }
    IItemDefinition Item { get; }
    int Amount { get; }
    bool IsEmpty { get; }
}
