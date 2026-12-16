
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
            (StoreId: 1, Url: model.SantehMollUrl),
            (StoreId: 2, Url: model.EnteroUrl),
            (StoreId: 3, Url: model.SatraUrl),
            (StoreId: 4, Url: model.SantehnikaOnlineUrl),
            (StoreId: 5, Url: model.SantehnikaTutUrl),
            (StoreId: 6, Url: model.SantehmagUrl)
        };

        var stores = await _db.Stores
            .ToDictionaryAsync(s => s.Id);

        // Проверка заполненных ссылок.
        foreach (var item in urls)
        {
            if (string.IsNullOrWhiteSpace(item.Url))
                continue;

            if (!Uri.TryCreate(
                    item.Url.Trim(),
                    UriKind.Absolute,
                    out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp &&
                 uri.Scheme != Uri.UriSchemeHttps))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Одна из ссылок имеет некорректный формат."
                );

                continue;
            }

            if (!stores.TryGetValue(item.StoreId, out var store))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Не удалось определить магазин. Проверьте базу данных."
                );

                continue;
            }

            bool correctDomain =
                uri.Host.Equals(
                    store.Domain,
                    StringComparison.OrdinalIgnoreCase)
                ||
                uri.Host.EndsWith(
                    "." + store.Domain,
                    StringComparison.OrdinalIgnoreCase);

            if (!correctDomain)
            {
                ModelState.AddModelError(
                    string.Empty,
                    $"Ссылка не соответствует магазину {store.Name}."
                );
            }
        }

        // Проверка заполнения формы.
        if (!ModelState.IsValid)
            return View(model);

        if (!urls.Any(x => !string.IsNullOrWhiteSpace(x.Url)))
        {
            ModelState.AddModelError(
                string.Empty,
                "Добавьте хотя бы одну ссылку на товар."
            );

            return View(model);
        }

        // Создание товара.
        var product = new Product
        {
            Name = model.Name,
            Article = model.Article,
            Description = model.Description,
            CreatedAt = DateTime.Now
        };

        _db.Products.Add(product);

        // Добавление ссылок на карточки товара.
        foreach (var item in urls)
        {
            if (string.IsNullOrWhiteSpace(item.Url))
                continue;

            product.StoreLinks.Add(new ProductStoreLink
            {
                StoreId = item.StoreId,
                Url = item.Url.Trim()
            });
        }

        await _db.SaveChangesAsync();

        TempData["Success"] = "Товар успешно добавлен.";

        return RedirectToAction(nameof(Index));
    }
}
