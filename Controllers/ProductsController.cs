
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PriceMonitoringSystem.Data;
using PriceMonitoringSystem.Models;
using PriceMonitoringSystem.ViewModels;

namespace PriceMonitoringSystem.Controllers;

public class ProductsController : Controller
{
    private readonly ApplicationDbContext _db;

    public ProductsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _db.Products
            .Include(p => p.StoreLinks)
            .ThenInclude(l => l.Store)
            .OrderBy(p => p.Name)
            .ToListAsync();

        return View(products);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ProductCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ProductCreateViewModel model)
    {
        var urls = new[]
        {
            (1, model.VodoparadUrl),
            (2, model.RusklimatUrl),
            (3, model.DomotexUrl),
            (4, model.Smesitel96Url),
            (5, model.SantehnikaOnlineUrl),
            (6, model.GipermarketdomUrl)
        };

        // Проверяем заполненные ссылки.
        foreach (var item in urls)
        {
            if (string.IsNullOrWhiteSpace(item.Item2))
                continue;

            if (!Uri.TryCreate(
                item.Item2,
                UriKind.Absolute,
                out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp &&
                 uri.Scheme != Uri.UriSchemeHttps))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Одна из ссылок имеет некорректный формат."
                );
            }
            else
            {
                var store = await _db.Stores.FindAsync(item.Item1);

                if (store == null ||
                    !uri.Host.EndsWith(
                        store.Domain,
                        StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        $"Ссылка не соответствует магазину {store?.Name}."
                    );
                }
            }
        }

        if (!ModelState.IsValid)
            return View(model);

        if (!urls.Any(x => !string.IsNullOrWhiteSpace(x.Item2)))
        {
            ModelState.AddModelError(
                string.Empty,
                "Добавьте хотя бы одну ссылку на товар."
            );

            return View(model);
        }

        var product = new Product
        {
            Name = model.Name,
            Article = model.Article,
            Description = model.Description,
            CreatedAt = DateTime.Now
        };

        _db.Products.Add(product);

        foreach (var item in urls)
        {
            if (string.IsNullOrWhiteSpace(item.Item2))
                continue;

            product.StoreLinks.Add(new ProductStoreLink
            {
                StoreId = item.Item1,
                Url = item.Item2.Trim()
            });
        }

        await _db.SaveChangesAsync();

        TempData["Success"] = "Товар успешно добавлен.";

        return RedirectToAction(nameof(Index));
    }
}
