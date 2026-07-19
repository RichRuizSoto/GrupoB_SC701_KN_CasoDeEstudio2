using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs
{
    public class ProductUpdateDto
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        public string Name { get; set; } = string.Empty;


        public string Description { get; set; } = string.Empty;


        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }


        public bool Available { get; set; }
    }
}