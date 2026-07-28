using InventoryAPI.Data;
using InventoryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Repositories
{
    public class OrderDetailsRepository : IOrderDetailsRepository
    {
        private readonly AppDbContext _context;

        public OrderDetailsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderDetails>> GetAllAsync()
        {
            return await _context.OrderDetails
                .Include(od => od.Product)
                .ToListAsync();
        }

        public async Task<IEnumerable<OrderDetails>> GetByOrderIdAsync(int orderId)
        {
            return await _context.OrderDetails
                .Include(od => od.Product)
                .Where(od => od.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<OrderDetails?> GetByIdAsync(int id)
        {
            return await _context.OrderDetails
                .Include(od => od.Product)
                .FirstOrDefaultAsync(od => od.Id == id);
        }

        public async Task AddAsync(OrderDetails orderDetail)
        {
            await _context.OrderDetails.AddAsync(orderDetail);
        }

        public void Update(OrderDetails orderDetail)
        {
            _context.OrderDetails.Update(orderDetail);
        }

        public void Remove(OrderDetails orderDetail)
        {
            _context.OrderDetails.Remove(orderDetail);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}