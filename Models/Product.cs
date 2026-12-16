namespace PriceMonitoringSystem.Models
{
    public class Product
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
