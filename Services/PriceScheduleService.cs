
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using PriceMonitoringSystem.Services;

namespace PriceMonitoringSystem.Services;

public class PriceScheduleService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PriceScheduleService> _logger;

    public PriceScheduleService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<PriceScheduleService> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        int interval = _configuration.GetValue<int>(
            "CollectionSettings:IntervalMinutes",
            1440
        );

        interval = Math.Max(interval, 1);

        using var timer = new PeriodicTimer(
            TimeSpan.FromMinutes(interval)
        );

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var collector = scope.ServiceProvider
                    .GetRequiredService<PriceCollector>();

                _logger.LogInformation(
                    "Запущен автоматический сбор цен."
                );

                await collector.CollectAllAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка автоматического сбора цен."
                );
            }
        }
    }
}
