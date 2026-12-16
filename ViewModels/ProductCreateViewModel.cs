
using System.ComponentModel.DataAnnotations;

namespace PriceMonitoringSystem.ViewModels;

public class ProductCreateViewModel
{
    [Required(ErrorMessage = "Введите название товара")]
    public string Name { get; set; } = string.Empty;

    public string? Article { get; set; }

    public string? Description { get; set; }

    public string VodoparadUrl { get; set; } = string.Empty;

    public string RusklimatUrl { get; set; } = string.Empty;

    public string DomotexUrl { get; set; } = string.Empty;

    public string Smesitel96Url { get; set; } = string.Empty;

    public string SantehnikaOnlineUrl { get; set; } = string.Empty;

    public string GipermarketdomUrl { get; set; } = string.Empty;
}
