using InventoryMVC.Models;
using InventoryMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryMVC.Controllers;

public sealed class ProductsController : Controller
{
    private readonly IInventoryApiClient _apiClient;

    public ProductsController(IInventoryApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(
        string? query,
        CancellationToken cancellationToken)
    {
        var model = new ProductIndexViewModel
        {
            Query = query
        };

        try
        {
            var products = await _apiClient.GetProductsAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(query))
            {
                products = products
                    .Where(product =>
                        product.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                        || product.Description.Contains(query, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            model.Products = products
                .OrderBy(product => product.Name)
                .ToList();
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            model.ErrorMessage = UiErrorMessages.From(exception);
        }

        return View(model);
    }

    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var product = await _apiClient.GetProductAsync(id, cancellationToken);

            if (product is null)
            {
                TempData["Error"] = "El producto solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            TempData["Error"] = UiErrorMessages.From(exception);
            return RedirectToAction(nameof(Index));
        }
    }

    public IActionResult Create()
    {
        return View(new ProductCreateInput());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ProductCreateInput input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        try
        {
            Normalize(input);
            var product = await _apiClient.CreateProductAsync(input, cancellationToken);

            TempData["Success"] = $"El producto {product.Name} fue creado correctamente.";
            return RedirectToAction(nameof(Details), new { id = product.Id });
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty, UiErrorMessages.From(exception));
            return View(input);
        }
    }

    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var product = await _apiClient.GetProductAsync(id, cancellationToken);

            if (product is null)
            {
                TempData["Error"] = "El producto solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }

            return View(new ProductEditInput
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Available = product.Available
            });
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            TempData["Error"] = UiErrorMessages.From(exception);
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        ProductEditInput input,
        CancellationToken cancellationToken)
    {
        if (id != input.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        try
        {
            Normalize(input);
            await _apiClient.UpdateProductAsync(id, input, cancellationToken);

            TempData["Success"] = "Los cambios del producto fueron guardados.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty, UiErrorMessages.From(exception));
            return View(input);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdjustStock(
        StockAdjustmentInput input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input.Quantity == 0)
        {
            TempData["Error"] = "Indique una cantidad distinta de cero para actualizar el stock.";
            return RedirectToAction(nameof(Details), new { id = input.ProductId });
        }

        try
        {
            await _apiClient.AdjustStockAsync(
                input.ProductId,
                input.Quantity,
                cancellationToken);

            var operation = input.Quantity > 0 ? "sumaron" : "restaron";
            TempData["Success"] =
                $"Se {operation} {Math.Abs(input.Quantity)} unidades del inventario.";

            return RedirectToAction(nameof(Details), new { id = input.ProductId });
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            TempData["Error"] = UiErrorMessages.From(exception);
            return RedirectToAction(nameof(Details), new { id = input.ProductId });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckStock(
        StockCheckInput input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "La cantidad a verificar debe ser mayor a cero.";
            return RedirectToAction(nameof(Details), new { id = input.ProductId });
        }

        try
        {
            var result = await _apiClient.CheckStockAsync(
                input.ProductId,
                input.Quantity,
                cancellationToken);

            TempData[result.Available ? "Success" : "Warning"] = result.Available
                ? $"Hay stock disponible para {input.Quantity} unidades."
                : $"No hay stock disponible para {input.Quantity} unidades.";

            return RedirectToAction(nameof(Details), new { id = input.ProductId });
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            TempData["Error"] = UiErrorMessages.From(exception);
            return RedirectToAction(nameof(Details), new { id = input.ProductId });
        }
    }

    private static void Normalize(ProductCreateInput input)
    {
        input.Name = input.Name.Trim();
        input.Description = input.Description.Trim();
    }

    private static void Normalize(ProductEditInput input)
    {
        input.Name = input.Name.Trim();
        input.Description = input.Description.Trim();
    }
}
