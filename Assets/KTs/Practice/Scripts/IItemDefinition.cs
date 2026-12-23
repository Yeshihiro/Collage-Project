using UnityEngine;

public interface IItemDefinition // определение предмета
{
    string ID { get; }
    string DisplayName { get; }
    Sprite Icon { get; }
    int MaxStackSize { get; }
    bool IsStackable { get; }
}
