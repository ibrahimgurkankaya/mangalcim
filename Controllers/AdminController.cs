using Microsoft.AspNetCore.Mvc;
using MangalcimWeb.Data;
using MangalcimWeb.Models;

namespace MangalcimWeb.Controllers;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;

    public AdminController(ApplicationDbContext db, IConfiguration config, IWebHostEnvironment env)
    {
        _db = db;
        _config = config;
        _env = env;
    }

    private bool IsAdmin() => HttpContext.Session.GetString("IsAdmin") == "true";

    // ── Login ──────────────────────────────────────────
    [HttpGet]
    public IActionResult Login() => IsAdmin() ? RedirectToAction("Dashboard") : View();

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        var cfgUser = _config["AdminCredentials:Username"];
        var cfgPass = _config["AdminCredentials:Password"];

        if (username == cfgUser && password == cfgPass)
        {
            HttpContext.Session.SetString("IsAdmin", "true");
            return RedirectToAction("Dashboard");
        }

        ViewBag.Error = "Kullanıcı adı veya şifre hatalı!";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    // ── Dashboard ──────────────────────────────────────
    public IActionResult Dashboard()
    {
        if (!IsAdmin()) return RedirectToAction("Login");

        ViewBag.ProductCount = _db.Products.Count();
        ViewBag.GalleryCount = _db.GalleryImages.Count();
        ViewBag.ActiveCount = _db.Products.Count(p => p.IsActive);
        return View();
    }

    // ── Products ───────────────────────────────────────
    public IActionResult Products()
    {
        if (!IsAdmin()) return RedirectToAction("Login");
        var products = _db.Products.OrderByDescending(p => p.CreatedAt).ToList();
        return View(products);
    }

    [HttpGet]
    public IActionResult AddProduct()
    {
        if (!IsAdmin()) return RedirectToAction("Login");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct(Product product, IFormFile? imageFile)
    {
        if (!IsAdmin()) return RedirectToAction("Login");

        if (imageFile != null && imageFile.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadsFolder);
            var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);
            product.ImageUrl = "/images/products/" + fileName;
        }

        product.CreatedAt = DateTime.Now;
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Ürün başarıyla eklendi!";
        return RedirectToAction("Products");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login");

        var product = await _db.Products.FindAsync(id);
        if (product != null)
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Ürün silindi.";
        }
        return RedirectToAction("Products");
    }

    [HttpPost]
    public async Task<IActionResult> ToggleProduct(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login");

        var product = await _db.Products.FindAsync(id);
        if (product != null)
        {
            product.IsActive = !product.IsActive;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Products");
    }

    // ── Gallery ───────────────────────────────────────
    public IActionResult Gallery()
    {
        if (!IsAdmin()) return RedirectToAction("Login");
        var images = _db.GalleryImages.OrderByDescending(g => g.CreatedAt).ToList();
        return View(images);
    }

    [HttpPost]
    public async Task<IActionResult> AddGallery(string title, IFormFile imageFile)
    {
        if (!IsAdmin()) return RedirectToAction("Login");

        if (imageFile != null && imageFile.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "gallery");
            Directory.CreateDirectory(uploadsFolder);
            var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            _db.GalleryImages.Add(new GalleryImage
            {
                Title = title,
                ImageUrl = "/images/gallery/" + fileName,
                CreatedAt = DateTime.Now
            });
            await _db.SaveChangesAsync();
            TempData["Success"] = "Fotoğraf eklendi!";
        }
        return RedirectToAction("Gallery");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteGallery(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login");

        var image = await _db.GalleryImages.FindAsync(id);
        if (image != null)
        {
            _db.GalleryImages.Remove(image);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Fotoğraf silindi.";
        }
        return RedirectToAction("Gallery");
    }
}
