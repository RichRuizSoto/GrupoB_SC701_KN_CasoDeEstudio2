using System.ComponentModel.DataAnnotations;

namespace InventoryMVC.Models;

public sealed class ProductViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool Available { get; set; }
}

public sealed class ProductIndexViewModel
{
    public IReadOnlyList<ProductViewModel> Products { get; set; } = [];
    public string? Query { get; set; }
    public string? ErrorMessage { get; set; }
}

public sealed class ProductCreateInput
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es requerida.")]
    [Display(Name = "Descripción")]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El precio debe ser mayor a cero.")]
    [Display(Name = "Precio")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    [Display(Name = "Stock inicial")]
    public int Stock { get; set; }

    [Display(Name = "Disponible para órdenes")]
    public bool Available { get; set; } = true;
}

public sealed class ProductEditInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es requerido.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es requerida.")]
    [Display(Name = "Descripción")]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El precio debe ser mayor a cero.")]
    [Display(Name = "Precio")]
    public decimal Price { get; set; }

    [Display(Name = "Disponible para órdenes")]
    public bool Available { get; set; }
}

public sealed class StockAdjustmentInput
{
    public int ProductId { get; set; }

    [Range(-1000000, 1000000, ErrorMessage = "La cantidad indicada no es válida.")]
    [Display(Name = "Cantidad a sumar o restar")]
    public int Quantity { get; set; }
}

public sealed class StockCheckInput
{
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
    [Display(Name = "Cantidad requerida")]
    public int Quantity { get; set; } = 1;
}

public sealed class StockCheckResponse
{
    public int ProductId { get; set; }
    public int RequestedQuantity { get; set; }
    public bool Available { get; set; }
}
