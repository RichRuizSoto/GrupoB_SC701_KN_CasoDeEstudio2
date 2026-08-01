using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using InventoryMVC.Models;

namespace InventoryMVC.Services;

public sealed class InventoryApiClient : IInventoryApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public InventoryApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<ProductViewModel>> GetProductsAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("api/products", cancellationToken);
        return await ReadAsync<List<ProductViewModel>>(response, cancellationToken) ?? [];
    }

    public async Task<ProductViewModel?> GetProductAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/products/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        return await ReadAsync<ProductViewModel>(response, cancellationToken);
    }

    public async Task<ProductViewModel> CreateProductAsync(
        ProductCreateInput input,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/products",
            input,
            JsonOptions,
            cancellationToken);

        return await ReadAsync<ProductViewModel>(response, cancellationToken)
            ?? throw new ApiException("La API no devolvió el producto creado.", response.StatusCode);
    }

    public async Task UpdateProductAsync(
        int id,
        ProductEditInput input,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PutAsJsonAsync(
            $"api/products/{id}",
            input,
            JsonOptions,
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task AdjustStockAsync(
        int id,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Patch, $"api/products/stock/{id}")
        {
            Content = JsonContent.Create(new { quantity }, options: JsonOptions)
        };

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task<StockCheckResponse> CheckStockAsync(
        int id,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(
            $"api/products/hasstock/{id}/{quantity}",
            cancellationToken);

        return await ReadAsync<StockCheckResponse>(response, cancellationToken)
            ?? throw new ApiException("La API no devolvió el resultado de stock.", response.StatusCode);
    }

    public async Task<IReadOnlyList<OrderSummaryViewModel>> GetOrdersAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("api/orders", cancellationToken);
        return await ReadAsync<List<OrderSummaryViewModel>>(response, cancellationToken) ?? [];
    }

    public async Task<OrderDetailViewModel?> GetOrderAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/orders/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        return await ReadAsync<OrderDetailViewModel>(response, cancellationToken);
    }

    public async Task<OrderDetailViewModel> CreateOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/orders",
            request,
            JsonOptions,
            cancellationToken);

        return await ReadAsync<OrderDetailViewModel>(response, cancellationToken)
            ?? throw new ApiException("La API no devolvió la orden creada.", response.StatusCode);
    }

    public async Task CancelOrderAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Patch, $"api/orders/{id}/cancel");
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static async Task<T?> ReadAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        var message = (int)response.StatusCode >= 500
            ? "No se pudo completar la operación en la API."
            : ExtractMessage(body)
                ?? $"La API respondió con el estado {(int)response.StatusCode}.";

        throw new ApiException(message, response.StatusCode);
    }

    private static string? ExtractMessage(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(body);

            if (document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("message", out var messageProperty))
            {
                return messageProperty.GetString();
            }

            if (document.RootElement.ValueKind == JsonValueKind.String)
            {
                return document.RootElement.GetString();
            }
        }
        catch (JsonException)
        {
            return body.Trim();
        }

        return body.Trim();
    }
}
