using System.Text.Json;
using ecommerce_starter.Models;

namespace ecommerce_starter.Services;

public sealed class SessionCartService
{
    private const string CartSessionKey = "cart-items";

    public IReadOnlyList<CartItem> GetItems(HttpContext httpContext)
    {
        var payload = httpContext.Session.GetString(CartSessionKey);
        if (string.IsNullOrWhiteSpace(payload))
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<CartItem>>(payload) ?? [];
    }

    public void AddItem(HttpContext httpContext, Product product)
    {
        var items = GetItems(httpContext).ToList();
        var existing = items.FirstOrDefault(x => x.ProductId == product.Id);

        if (existing is null)
        {
            items.Add(new CartItem(product.Id, product.Name, product.Price, 1));
        }
        else
        {
            items.Remove(existing);
            items.Add(existing with { Quantity = existing.Quantity + 1 });
        }

        Save(httpContext, items);
    }

    public void RemoveItem(HttpContext httpContext, int productId)
    {
        var items = GetItems(httpContext).ToList();
        var existing = items.FirstOrDefault(x => x.ProductId == productId);
        if (existing is null)
        {
            return;
        }

        if (existing.Quantity <= 1)
        {
            items.Remove(existing);
        }
        else
        {
            items.Remove(existing);
            items.Add(existing with { Quantity = existing.Quantity - 1 });
        }

        Save(httpContext, items);
    }

    private static void Save(HttpContext httpContext, IReadOnlyList<CartItem> items)
    {
        var payload = JsonSerializer.Serialize(items);
        httpContext.Session.SetString(CartSessionKey, payload);
    }
}
