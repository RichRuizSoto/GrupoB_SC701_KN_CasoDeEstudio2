using InventoryAPI.Models;
using InventoryAPI.Repositories;

namespace InventoryAPI.Services
{
    public class OrderDetailsService : IOrderDetailsService
    {
        private readonly IOrderDetailsRepository _repository;

        public OrderDetailsService(IOrderDetailsRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<OrderDetails>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<OrderDetails>> GetByOrderIdAsync(int orderId)
        {
            return await _repository.GetByOrderIdAsync(orderId);
        }

        public async Task<OrderDetails?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<OrderDetails> CreateAsync(OrderDetails orderDetail)
        {
            if (orderDetail.Quantity <= 0)
            {
                throw new Exception("La cantidad debe ser mayor a cero.");
            }

            if (orderDetail.UnitPrice < 0)
            {
                throw new Exception("El precio unitario no puede ser negativo.");
            }

            await _repository.AddAsync(orderDetail);
            await _repository.SaveAsync();

            return orderDetail;
        }

        public async Task<bool> UpdateAsync(int id, OrderDetails orderDetail)
        {
            var existing = await _repository.GetByIdAsync(id);

            if (existing == null)
            {
                return false;
            }

            existing.ProductId = orderDetail.ProductId;
            existing.ProductName = orderDetail.ProductName;
            existing.Quantity = orderDetail.Quantity;
            existing.UnitPrice = orderDetail.UnitPrice;

            _repository.Update(existing);
            await _repository.SaveAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);

            if (existing == null)
            {
                return false;
            }

            _repository.Remove(existing);
            await _repository.SaveAsync();

            return true;
        }
    }
}