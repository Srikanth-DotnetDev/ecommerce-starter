using ecommerce_starter.Models;
using ecommerce_starter.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ecommerce_starter.Controllers;

[Authorize]
public sealed class CartController : Controller
{
    private readonly ProductCatalogService _catalogService;
    private readonly SessionCartService _cartService;

    public CartController(ProductCatalogService catalogService, SessionCartService cartService)
    {
        _catalogService = catalogService;
        _cartService = cartService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(int productId)
    {
        var product = _catalogService.GetById(productId);
        if (product is null)
        {
            return NotFound();
        }

        _cartService.AddItem(HttpContext, product);
        return RedirectToAction("Index", "Store");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        _cartService.RemoveItem(HttpContext, productId);
        return RedirectToAction(nameof(Summary));
    }

    [HttpGet]
    public IActionResult Summary()
    {
        var model = new CartSummaryViewModel
        {
            Items = _cartService.GetItems(HttpContext)
        };

        return View(model);
    }
}
