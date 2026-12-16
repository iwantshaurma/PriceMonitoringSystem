
using System.ComponentModel.DataAnnotations;

namespace PriceMonitoringSystem.Models;

public class PriceRecord
{
    public int Id { get; set; }

    public int ProductStoreLinkId { get; set; }

    public ProductStoreLink ProductStoreLink { get; set; } = null!;

    [Range(0.01, 1000000000)]
    public decimal Price { get; set; }

    public DateTime CollectedAt { get; set; } = DateTime.Now;
}
