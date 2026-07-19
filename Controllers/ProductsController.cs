using InventoryAPI.DTOs;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }



        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var products = await _service.GetAllAsync();

            return Ok(products);
        }



        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);

            if (product == null)
                return NotFound(new
                {
                    message = "Producto no encontrado."
                });

            return Ok(product);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(ProductCreateDto dto)
        {
            try
            {
                var product = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = product.Id },
                    product
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }


        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(
            int id,
            ProductUpdateDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "Producto no encontrado."
                });
            }

            return NoContent();
        }


        [HttpPatch("stock/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStock(
            int id,
            StockDto dto)
        {
            var updated = await _service.UpdateStockAsync(
                id,
                dto.Quantity
            );

            if (!updated)
            {
                return BadRequest(new
                {
                    message = "No fue posible actualizar el stock. Verifique el producto y la cantidad."
                });
            }

            return Ok(new
            {
                message = "Stock actualizado correctamente."
            });
        }


        [HttpGet("hasstock/{id}/{quantity}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> HasStock(
            int id,
            int quantity)
        {
            var hasStock = await _service.HasStockAsync(
                id,
                quantity
            );

            return Ok(new
            {
                productId = id,
                requestedQuantity = quantity,
                available = hasStock
            });
        }
    }
}