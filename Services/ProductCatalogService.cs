using ecommerce_starter.Models;

namespace ecommerce_starter.Services;

public sealed class ProductCatalogService
{
    private static readonly IReadOnlyList<Product> Products =
    [
        new(1, "Noise-Canceling Headphones", "Wireless over-ear headphones with active noise cancellation.", 149.99m),
        new(2, "Mechanical Keyboard", "Compact mechanical keyboard with hot-swappable switches.", 89.00m),
        new(3, "4K Webcam", "Ultra HD webcam for meetings and streaming.", 109.50m),
        new(4, "USB-C Dock", "Multi-port dock with HDMI, Ethernet, and fast charging.", 79.99m),
        new(5, "Ergonomic Office Chair", "High-back chair with lumbar support and breathable mesh.", 249.00m)
    ];

    public IReadOnlyList<Product> GetAll() => Products;

    public Product? GetById(int productId) => Products.FirstOrDefault(x => x.Id == productId);
}
