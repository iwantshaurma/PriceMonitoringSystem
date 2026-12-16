
namespace PriceMonitoringSystem.Models;

public class CollectionLog
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string ProductName { get; set; } = string.Empty;

    public string StoreName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
