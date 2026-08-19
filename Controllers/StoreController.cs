using ecommerce_starter.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ecommerce_starter.Controllers;

[Authorize]
public sealed class StoreController : Controller
{
    private readonly ProductCatalogService _catalogService;

    public StoreController(ProductCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var products = _catalogService.GetAll();
        return View(products);
    }
}
