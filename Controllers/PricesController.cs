
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PriceMonitoringSystem.Data;
using PriceMonitoringSystem.Services;

namespace PriceMonitoringSystem.Controllers;

public class PricesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly PriceCollector _collector;

    public PricesController(
        ApplicationDbContext db,
        PriceCollector collector)
    {
        _db = db;
        _collector = collector;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _db.Products
            .Include(p => p.StoreLinks)
            .ThenInclude(l => l.Store)
            .Include(p => p.StoreLinks)
            .ThenInclude(l => l.PriceRecords)
            .OrderBy(p => p.Name)
            .ToListAsync();

        return View(products);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Collect()
    {
        await _collector.CollectAllAsync();

        TempData["Message"] =
            "Сбор цен завершён. Проверьте результаты и журнал работы.";

        return RedirectToAction(nameof(Index));
    }
}
