using InventoryAPI.Models;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderDetailsController : ControllerBase
    {
        private readonly IOrderDetailsService _orderDetailsService;

        public OrderDetailsController(IOrderDetailsService orderDetailsService)
        {
            _orderDetailsService = orderDetailsService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDetails>>> GetAll()
        {
            var details = await _orderDetailsService.GetAllAsync();
            return Ok(details);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDetails>> GetById(int id)
        {
            var detail = await _orderDetailsService.GetByIdAsync(id);

            if (detail == null)
            {
                return NotFound();
            }

            return Ok(detail);
        }

        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<IEnumerable<OrderDetails>>> GetByOrderId(int orderId)
        {
            var details = await _orderDetailsService.GetByOrderIdAsync(orderId);
            return Ok(details);
        }

        [HttpPost]
        public async Task<ActionResult<OrderDetails>> Create([FromBody] OrderDetails orderDetail)
        {
            try
            {
                var created = await _orderDetailsService.CreateAsync(orderDetail);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] OrderDetails orderDetail)
        {
            try
            {
                var updated = await _orderDetailsService.UpdateAsync(id, orderDetail);

                if (!updated)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _orderDetailsService.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}