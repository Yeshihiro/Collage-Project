namespace StrangeGame.Shop
{
    public enum PurchaseResult
    {
        Success,
        InvalidItem,
        NotEnoughResources,
        InventoryFull
    }

    public interface IPurchaseGateway
    {
        PurchaseResult TryPurchase(ShopItemDefinition item);
    }
}