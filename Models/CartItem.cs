namespace ecommerce_starter.Models;

public sealed record CartItem(int ProductId, string Name, decimal UnitPrice, int Quantity)
{
    public decimal LineTotal => UnitPrice * Quantity;
}
