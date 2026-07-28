using InventoryAPI.Models;

namespace InventoryAPI.Repositories
{
    public interface IOrderDetailsRepository
    {
        Task<IEnumerable<OrderDetails>> GetAllAsync();
        Task<IEnumerable<OrderDetails>> GetByOrderIdAsync(int orderId);
        Task<OrderDetails?> GetByIdAsync(int id);
        Task AddAsync(OrderDetails orderDetail);
        void Update(OrderDetails orderDetail);
        void Remove(OrderDetails orderDetail);
        Task SaveAsync();
    }
}