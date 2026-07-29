namespace InventoryAPI.DTOs
{
    public class CreateOrderRequestDto
    {
        public List<CreateOrderDetailDto> Details { get; set; } = new();
    }
}
