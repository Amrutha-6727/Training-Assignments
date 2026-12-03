
using eCommerce.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Areas.Products.Controllers;

[Area("Products")]
public class HomeController : Controller
{
    private readonly ProductService _productService;

    public HomeController(ProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProductsAsync();

        return View(products);
    }

    public async Task<IActionResult> Details(int id) 
    {
        var product = await _productService.GetProductDetailsAsync(id);
        return View(product);

    }

    public async Task<IActionResult> CatWiseProducts(int id)
    {
        var allProducts = await _productService.GetAllProductsAsync();

        var products = allProducts
            .Where(p => p.CategoryId == id)
            .ToList();

        return View("Index", products);
    }
}
