using System.Diagnostics;
using InventoryMVC.Models;
using InventoryMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryMVC.Controllers;

public sealed class HomeController : Controller
{
    private const int LowStockThreshold = 5;
    private readonly IInventoryApiClient _apiClient;

    public HomeController(IInventoryApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new DashboardViewModel();

        try
        {
            var productsTask = _apiClient.GetProductsAsync(cancellationToken);
            var ordersTask = _apiClient.GetOrdersAsync(cancellationToken);

            await Task.WhenAll(productsTask, ordersTask);

            var products = await productsTask;
            var orders = await ordersTask;

            model.ProductCount = products.Count;
            model.AvailableProductCount = products.Count(product => product.Available);
            model.LowStockCount = products.Count(
                product => product.Stock > 0 && product.Stock <= LowStockThreshold);
            model.TotalInventoryUnits = products.Sum(product => product.Stock);
            model.OrderCount = orders.Count;
            model.PendingOrderCount = orders.Count(
                order => string.Equals(
                    order.Status,
                    "Pendiente",
                    StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception exception) when (
            exception is ApiException or HttpRequestException or TaskCanceledException)
        {
            model.ErrorMessage = UiErrorMessages.From(exception);
        }

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
