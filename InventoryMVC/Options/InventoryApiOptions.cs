namespace InventoryMVC.Options;

public sealed class InventoryApiOptions
{
    public const string SectionName = "InventoryApi";

    public string BaseUrl { get; set; } = string.Empty;
}
