using Microsoft.AspNetCore.Mvc;
using MangalcimWeb.Data;
using Microsoft.EntityFrameworkCore;

namespace MangalcimWeb.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var featuredProducts = _db.Products
            .Where(p => p.IsActive)
            .Take(6)
            .ToList();
        return View(featuredProducts);
    }

    public IActionResult Menu()
    {
        var products = _db.Products
            .Where(p => p.IsActive)
            .OrderBy(p => p.Category)
            .ToList();

        var grouped = products.GroupBy(p => p.Category).ToDictionary(g => g.Key, g => g.ToList());
        return View(grouped);
    }

    public IActionResult Gallery()
    {
        var images = _db.GalleryImages.OrderByDescending(g => g.CreatedAt).ToList();
        return View(images);
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
