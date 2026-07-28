using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface IOrderDetailsService
    {
        Task<IEnumerable<OrderDetails>> GetAllAsync();
        Task<IEnumerable<OrderDetails>> GetByOrderIdAsync(int orderId);
        Task<OrderDetails?> GetByIdAsync(int id);
        Task<OrderDetails> CreateAsync(OrderDetails orderDetail);
        Task<bool> UpdateAsync(int id, OrderDetails orderDetail);
        Task<bool> DeleteAsync(int id);
    }
}