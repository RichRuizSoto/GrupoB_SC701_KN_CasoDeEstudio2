using InventoryAPI.Controllers;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderDetailsRepository _orderDetailsRepository;
        private readonly IProductRepository _productRepository;
        private readonly IProductService _productService;
        private readonly AppDbContext _context;

        public OrderService(
            IOrderRepository orderRepository,
            IOrderDetailsRepository orderDetailsRepository,
            IProductRepository productRepository,
            IProductService productService,
            AppDbContext context)
        {
            _orderRepository = orderRepository;
            _orderDetailsRepository = orderDetailsRepository;
            _productRepository = productRepository;
            _productService = productService;
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _orderRepository.GetAllAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _orderRepository.GetByIdAsync(id);
        }

        public async Task<Order> CreateAsync(CreateOrderRequestDto dto)
        {
            if (dto.Details == null || !dto.Details.Any())
            {
                throw new Exception("La orden debe contener al menos un producto.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var order = new Order
                {
                    Status = OrderStatus.Pendiente,
                    CreatedAt = DateTime.UtcNow,
                    TotalAmount = 0
                };

                await _orderRepository.AddAsync(order);
                await _orderRepository.SaveAsync();

                decimal totalAmount = 0;

                foreach (var item in dto.Details)
                {
                    if (item.Quantity <= 0)
                    {
                        throw new Exception("La cantidad debe ser mayor a cero.");
                    }

                    var product = await _productRepository.GetByIdAsync(item.ProductId);

                    if (product == null)
                    {
                        throw new Exception($"El producto con id {item.ProductId} no existe.");
                    }

                    if (!product.Available)
                    {
                        throw new Exception($"El producto {product.Name} no está disponible.");
                    }

                    if (!await _productService.HasStockAsync(item.ProductId, item.Quantity))
                    {
                        throw new Exception($"No hay stock suficiente para el producto {product.Name}.");
                    }

                    product.Stock -= item.Quantity;
                    product.Available = product.Stock > 0;

                    _productRepository.Update(product);

                    var orderDetail = new OrderDetails
                    {
                        OrderId = order.Id,
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    };

                    totalAmount += orderDetail.TotalPrice;

                    await _orderDetailsRepository.AddAsync(orderDetail);
                }

                order.TotalAmount = totalAmount;
                _orderRepository.Update(order);

                await _orderRepository.SaveAsync();
                await transaction.CommitAsync();

                return await _orderRepository.GetByIdAsync(order.Id) ?? order;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> CancelAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var order = await _orderRepository.GetByIdAsync(id);

                if (order == null)
                {
                    return false;
                }

                if (order.Status == OrderStatus.Cancelado)
                {
                    return false;
                }

                if (order.Status == OrderStatus.Completado)
                {
                    throw new Exception("No se puede cancelar una orden completada.");
                }

                foreach (var detail in order.Details)
                {
                    var product = await _productRepository.GetByIdAsync(detail.ProductId);

                    if (product != null)
                    {
                        product.Stock += detail.Quantity;
                        product.Available = product.Stock > 0;
                        _productRepository.Update(product);
                    }
                }

                order.Status = OrderStatus.Cancelado;
                order.UpdatedAt = DateTime.UtcNow;

                _orderRepository.Update(order);

                await _orderRepository.SaveAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> CompleteAsync(int id)
        {

            var order = await _orderRepository.GetByIdAsync(id);
            
            if (order == null)
            {
                return false;
            }
            
            if (order.Status == OrderStatus.Completado)
            {
                return false;
            }
            
            if (order.Status == OrderStatus.Cancelado)
            {
                throw new Exception("No se puede completar una orden cancelada.");
            }

            order.Status = OrderStatus.Completado;
            order.UpdatedAt = DateTime.UtcNow;
            
            _orderRepository.Update(order);
            
            await _orderRepository.SaveAsync();

            return true;
        }
    }
}