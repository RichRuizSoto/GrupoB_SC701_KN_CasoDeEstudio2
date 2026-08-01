namespace InventoryMVC.Models;

public sealed class DashboardViewModel
{
    public int ProductCount { get; set; }
    public int AvailableProductCount { get; set; }
    public int LowStockCount { get; set; }
    public int TotalInventoryUnits { get; set; }
    public int OrderCount { get; set; }
    public int PendingOrderCount { get; set; }
    public string? ErrorMessage { get; set; }
}
