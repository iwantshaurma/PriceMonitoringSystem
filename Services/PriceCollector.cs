
using Microsoft.EntityFrameworkCore;
using PriceMonitoringSystem.Data;
using PriceMonitoringSystem.Models;
using System.Net;

namespace PriceMonitoringSystem.Services
{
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
            // Не допускаем одновременного запуска нескольких сборов.
            if (!await CollectionLock.WaitAsync(0, cancellationToken))
            {
                _logger.LogWarning("Сбор цен уже выполняется.");
                return;
            }

            try
            {
                var links = await _db.ProductStoreLinks
                    .Include(x => x.Product)
                    .Include(x => x.Store)
                    .ToListAsync(cancellationToken);

                if (links.Count == 0)
                {
                    _logger.LogInformation(
                        "Сбор цен не выполнен: ссылки на товары отсутствуют.");
                    return;
                }

                var client = _httpClientFactory.CreateClient("PriceCollector");

                foreach (var link in links)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    try
                    {
                        _logger.LogInformation(
                            "Получение цены: {Product}, магазин {Store}",
                            link.Product.Name,
                            link.Store.Name);

                        using var response = await client.GetAsync(
                            link.Url,
                            cancellationToken);

                        response.EnsureSuccessStatusCode();

                        var html = await response.Content.ReadAsStringAsync(
                            cancellationToken);

                        var price = PriceParser.ExtractPrice(html);

                        if (price == null || price <= 0)
                        {
                            await WriteLog(
                                link,
                                "Ошибка",
                                "Не удалось определить цену на странице.",
                                cancellationToken);

                            continue;
                        }

                        var record = new PriceRecord
                        {
                            ProductStoreLinkId = link.Id,
                            Price = price.Value,
                            CollectedAt = DateTime.Now
                        };

                        _db.PriceRecords.Add(record);

                        await WriteLog(
                            link,
                            "Успешно",
                            $"Получена цена: {price.Value:N2} руб.",
                            cancellationToken);

                        await _db.SaveChangesAsync(cancellationToken);

                        _logger.LogInformation(
                            "Цена сохранена: {Product}, {Store}, {Price}",
                            link.Product.Name,
                            link.Store.Name,
                            price.Value);
                    }
                    catch (OperationCanceledException)
                        when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Ошибка сбора цены для товара {Product} в магазине {Store}",
                            link.Product.Name,
                            link.Store.Name);

                        await WriteLog(
                            link,
                            "Ошибка",
                            ex.Message,
                            cancellationToken);
                    }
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
            string message,
            CancellationToken cancellationToken)
        {
            var log = new CollectionLog
            {
                CreatedAt = DateTime.Now,
                ProductName = link.Product.Name,
                StoreName = link.Store.Name,
                Status = status,
                Message = message
            };

            _db.CollectionLogs.Add(log);

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
