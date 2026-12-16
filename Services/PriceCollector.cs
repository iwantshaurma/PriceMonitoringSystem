
using Microsoft.EntityFrameworkCore;
using PriceMonitoringSystem.Data;
using PriceMonitoringSystem.Models;

namespace PriceMonitoringSystem.Services;

public class PriceCollector
{
    private readonly ApplicationDbContext _db;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<PriceCollector> _logger;

    private static readonly SemaphoreSlim CollectionLock = new(1, 1);

    public PriceCollector(
        ApplicationDbContext db,
        IHttpClientFactory httpClientFactory,
        ILogger<PriceCollector> logger)
    {
        _db = db;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task CollectAllAsync(
        CancellationToken cancellationToken = default)
    {
        if (!await CollectionLock.WaitAsync(
            0, cancellationToken))
        {
            return;
        }

        try
        {
            var links = await _db.ProductStoreLinks
                .Include(x => x.Product)
                .Include(x => x.Store)
                .ToListAsync(cancellationToken);

            var client = _httpClientFactory
                .CreateClient("PriceCollector");

            foreach (var link in links)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    using var response = await client.GetAsync(
                        link.Url,
                        cancellationToken
                    );

                    response.EnsureSuccessStatusCode();

                    string html = await response.Content
                        .ReadAsStringAsync(cancellationToken);

                    decimal? price = PriceParser.ExtractPrice(html);

                    if (!price.HasValue)
                    {
                        await WriteLog(
                            link,
                            "Ошибка",
                            "Не удалось обнаружить цену на странице."
                        );

                        continue;
                    }

                    _db.PriceRecords.Add(new PriceRecord
                    {
                        ProductStoreLinkId = link.Id,
                        Price = price.Value,
                        CollectedAt = DateTime.Now
                    });

                    await WriteLog(
                        link,
                        "Успешно",
                        $"Получена цена: {price.Value:N2} руб."
                    );

                    _logger.LogInformation(
                        "Получена цена {Price} для {Product} в {Store}",
                        price.Value,
                        link.Product.Name,
                        link.Store.Name
                    );
                }
                catch (OperationCanceledException)
                    when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    await WriteLog(
                        link,
                        "Ошибка",
                        ex.Message
                    );

                    _logger.LogError(
                        ex,
                        "Ошибка сбора цены для {Product} в {Store}",
                        link.Product.Name,
                        link.Store.Name
                    );
                }

                await _db.SaveChangesAsync(cancellationToken);
            }
        }
        finally
        {
            CollectionLock.Release();
        }
    }

    private async Task WriteLog(
        ProductStoreLink link,
        string status,
        string message)
    {
        _db.CollectionLogs.Add(new CollectionLog
        {
            CreatedAt = DateTime.Now,
            ProductName = link.Product.Name,
            StoreName = link.Store.Name,
            Status = status,
            Message = message
        });

        await _db.SaveChangesAsync();
    }
}
