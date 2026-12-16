
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PriceMonitoringSystem.Data;

namespace PriceMonitoringSystem.Controllers;

public class LogsController : Controller
{
    private readonly ApplicationDbContext _db;

    public LogsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var logs = await _db.CollectionLogs
            .OrderByDescending(x => x.CreatedAt)
            .Take(500)
            .ToListAsync();

        return View(logs);
    }

    public async Task<IActionResult> History()
    {
        var records = await _db.PriceRecords
            .Include(x => x.ProductStoreLink)
            .ThenInclude(x => x.Product)
            .Include(x => x.ProductStoreLink)
            .ThenInclude(x => x.Store)
            .OrderByDescending(x => x.CollectedAt)
            .Take(1000)
            .ToListAsync();

        return View(records);
    }
}
