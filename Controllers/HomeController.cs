
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PriceMonitoringSystem.Data;

namespace PriceMonitoringSystem.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await _db.Products.CountAsync();

        ViewBag.StoreCount = await _db.Stores.CountAsync();

        ViewBag.LinkCount = await _db.ProductStoreLinks.CountAsync();

        ViewBag.PriceCount = await _db.PriceRecords.CountAsync();

        ViewBag.ErrorCount = await _db.CollectionLogs
            .CountAsync(x => x.Status == "Ошибка");

        ViewBag.LastCollection = await _db.CollectionLogs
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => (DateTime?)x.CreatedAt)
            .FirstOrDefaultAsync();

        return View();
    }
}
