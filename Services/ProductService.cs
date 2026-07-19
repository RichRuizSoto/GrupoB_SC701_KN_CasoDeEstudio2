using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Repositories;

namespace InventoryAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Product> CreateAsync(ProductCreateDto dto)
        {
            var existingProduct =
                (await _repository.GetAllAsync())
                .FirstOrDefault(x => x.Name == dto.Name);


            if (existingProduct != null)
            {
                throw new Exception("Ya existe un producto con ese nombre.");
            }


            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                Available = dto.Available
            };


            await _repository.AddAsync(product);
            await _repository.SaveAsync();

            return product;
        }

        public async Task<bool> UpdateAsync(int id, ProductUpdateDto dto)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return false;

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Available = dto.Available;

            _repository.Update(product);
            await _repository.SaveAsync();

            return true;
        }

        public async Task<bool> UpdateStockAsync(int id, int quantity)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return false;

            if (product.Stock + quantity < 0)
                return false;

            product.Stock += quantity;

            _repository.Update(product);
            await _repository.SaveAsync();

            return true;
        }

        public async Task<bool> HasStockAsync(int id, int quantity)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return false;

            return product.Available && product.Stock >= quantity;
        }
    }
}