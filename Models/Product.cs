
using System.ComponentModel.DataAnnotations;

namespace PriceMonitoringSystem.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название товара")]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Article { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<ProductStoreLink> StoreLinks { get; set; }
        = new List<ProductStoreLink>();
}
