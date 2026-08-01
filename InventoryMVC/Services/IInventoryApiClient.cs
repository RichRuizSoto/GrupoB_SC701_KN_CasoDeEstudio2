using InventoryMVC.Models;

namespace InventoryMVC.Services;

public interface IInventoryApiClient
{
    Task<IReadOnlyList<ProductViewModel>> GetProductsAsync(CancellationToken cancellationToken = default);
    Task<ProductViewModel?> GetProductAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductViewModel> CreateProductAsync(ProductCreateInput input, CancellationToken cancellationToken = default);
    Task UpdateProductAsync(int id, ProductEditInput input, CancellationToken cancellationToken = default);
    Task AdjustStockAsync(int id, int quantity, CancellationToken cancellationToken = default);
    Task<StockCheckResponse> CheckStockAsync(int id, int quantity, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderSummaryViewModel>> GetOrdersAsync(CancellationToken cancellationToken = default);
    Task<OrderDetailViewModel?> GetOrderAsync(int id, CancellationToken cancellationToken = default);
    Task<OrderDetailViewModel> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task CancelOrderAsync(int id, CancellationToken cancellationToken = default);
}
