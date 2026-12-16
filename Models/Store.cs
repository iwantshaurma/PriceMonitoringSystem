
using System.ComponentModel.DataAnnotations;

namespace PriceMonitoringSystem.Models;

public class Store
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Domain { get; set; } = string.Empty;

    public ICollection<ProductStoreLink> ProductLinks { get; set; }
        = new List<ProductStoreLink>();
}
