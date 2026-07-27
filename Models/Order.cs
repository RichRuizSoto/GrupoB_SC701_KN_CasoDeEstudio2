using Microsoft.AspNetCore.Routing.Constraints;

namespace InventoryAPI.Models
{
    public class Order
    {
        public int Id { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public ICollection<OrderDetails> Details { get; set; } = new List<OrderDetails>();
    }

    public enum OrderStatus
    {
        Pendiente,
        EnProceso,
        Completado,
        Cancelado
    }

}
