using System.ComponentModel.DataAnnotations;

namespace InventoryMVC.Models;

public sealed class OrderSummaryViewModel
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public decimal TotalAmount { get; set; }
}

public sealed class OrderDetailViewModel
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public List<OrderItemViewModel> Details { get; set; } = [];
}

public sealed class OrderItemViewModel
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}

public sealed class OrderIndexViewModel
{
    public IReadOnlyList<OrderSummaryViewModel> Orders { get; set; } = [];
    public string? ErrorMessage { get; set; }
}

public sealed class CreateOrderViewModel
{
    public List<CreateOrderItemInput> Items { get; set; } = [];
    public IReadOnlyList<ProductViewModel> Products { get; set; } = [];
    public string? ErrorMessage { get; set; }
}

public sealed class CreateOrderItemInput
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    [Display(Name = "Producto")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
    [Display(Name = "Cantidad")]
    public int Quantity { get; set; } = 1;
}

public sealed class CreateOrderRequest
{
    public List<CreateOrderDetailRequest> Details { get; set; } = [];
}

public sealed class CreateOrderDetailRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
