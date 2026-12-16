
using System.ComponentModel.DataAnnotations;

namespace PriceMonitoringSystem.Models;

public class ProductStoreLink
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int StoreId { get; set; }

    public Store Store { get; set; } = null!;

    [Required]
    [Url(ErrorMessage = "Введите корректную ссылку")]
    public string Url { get; set; } = string.Empty;

    public ICollection<PriceRecord> PriceRecords { get; set; }
        = new List<PriceRecord>();
}
