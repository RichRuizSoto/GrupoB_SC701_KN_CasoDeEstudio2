using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs
{
    public class ProductCreateDto
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string Name { get; set; } = string.Empty;


        [Required(ErrorMessage = "La descripción es requerida")]
        public string Description { get; set; } = string.Empty;


        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Price { get; set; }


        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }


        public bool Available { get; set; } = true;
    }
}