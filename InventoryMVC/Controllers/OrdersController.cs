using InventoryMVC.Models;
using InventoryMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryMVC.Controllers;

public sealed class OrdersController : Controller
{
    private readonly IInventoryApiClient _apiClient;

    public OrdersController(IInventoryApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new OrderIndexViewModel();

        try
        {
            model.Orders = (await _apiClient.GetOrdersAsync(cancellationToken))
                .OrderByDescending(order => order.CreatedAt)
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
            var order = await _apiClient.GetOrderAsync(id, cancellationToken);

            if (order is null)
            {
                TempData["Error"] = "La orden solicitada no existe.";
                return RedirectToAction(nameof(Index));
            }

            return View(order);
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            TempData["Error"] = UiErrorMessages.From(exception);
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new CreateOrderViewModel
        {
            Items = [new CreateOrderItemInput()]
        };

        await PopulateProductsAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateOrderViewModel model,
        CancellationToken cancellationToken)
    {
        await PopulateProductsAsync(model, cancellationToken);

        if (!string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            return View(model);
        }

        if (model.Items.Count == 0)
        {
            ModelState.AddModelError(nameof(model.Items), "Agregue al menos un producto.");
        }

        if (model.Items
            .Where(item => item.ProductId > 0)
            .GroupBy(item => item.ProductId)
            .Any(group => group.Count() > 1))
        {
            ModelState.AddModelError(
                nameof(model.Items),
                "Cada producto debe aparecer una sola vez en la orden.");
        }

        var productsById = model.Products.ToDictionary(product => product.Id);

        for (var index = 0; index < model.Items.Count; index++)
        {
            var item = model.Items[index];

            if (!productsById.TryGetValue(item.ProductId, out var product))
            {
                ModelState.AddModelError(
                    $"Items[{index}].ProductId",
                    "El producto seleccionado no está disponible.");
                continue;
            }

            if (item.Quantity > product.Stock)
            {
                ModelState.AddModelError(
                    $"Items[{index}].Quantity",
                    $"Solo hay {product.Stock} unidades disponibles.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var order = await _apiClient.CreateOrderAsync(
                new CreateOrderRequest
                {
                    Details = model.Items
                        .Select(item => new CreateOrderDetailRequest
                        {
                            ProductId = item.ProductId,
                            Quantity = item.Quantity
                        })
                        .ToList()
                },
                cancellationToken);

            TempData["Success"] = $"La orden #{order.Id} fue creada correctamente.";
            return RedirectToAction(nameof(Details), new { id = order.Id });
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty, UiErrorMessages.From(exception));
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await _apiClient.CancelOrderAsync(id, cancellationToken);
            TempData["Success"] = $"La orden #{id} fue cancelada y el stock fue reintegrado.";
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            TempData["Error"] = UiErrorMessages.From(exception);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateProductsAsync(
        CreateOrderViewModel model,
        CancellationToken cancellationToken)
    {
        try
        {
            model.Products = (await _apiClient.GetProductsAsync(cancellationToken))
                .Where(product => product.Available && product.Stock > 0)
                .OrderBy(product => product.Name)
                .ToList();
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            model.Products = [];
            model.ErrorMessage = UiErrorMessages.From(exception);
        }
    }
}
