
using System.ComponentModel.DataAnnotations;

namespace PriceMonitoringSystem.ViewModels;

public class ProductCreateViewModel
{
    [Required(ErrorMessage = "Введите название товара")]
    public string Name { get; set; } = string.Empty;

    public string? Article { get; set; }

    public string? Description { get; set; }

    public string SantehMollUrl { get; set; } = string.Empty;

    public string EnteroUrl { get; set; } = string.Empty;

    public string SatraUrl { get; set; } = string.Empty;

    public string SantehnikaOnlineUrl { get; set; } = string.Empty;

    public string SantehnikaTutUrl { get; set; } = string.Empty;

    public string SantehmagUrl { get; set; } = string.Empty;
}
