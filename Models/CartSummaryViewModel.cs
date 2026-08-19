namespace ecommerce_starter.Models;

public sealed class CartSummaryViewModel
{
    public IReadOnlyList<CartItem> Items { get; init; } = [];
    public decimal GrandTotal => Items.Sum(x => x.LineTotal);
}
