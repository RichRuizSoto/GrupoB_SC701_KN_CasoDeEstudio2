namespace InventoryAPI.DTOs
{
    public class OrderDetailDto
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderDetailDto> Details { get; set; } = new();
    }
}
