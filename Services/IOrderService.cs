using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
        Task<Order> CreateAsync(CreateOrderRequestDto dto);
        Task<bool> CancelAsync(int id);
        Task<bool> CompleteAsync(int id);
    }
}