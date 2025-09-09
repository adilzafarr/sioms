using System.ComponentModel.DataAnnotations;

namespace SIOMS.Models
{
    public class WarehouseStock
    {
        [Range(1, int.MaxValue, ErrorMessage = "Warehouse ID must be a positive integer")]
        public int WarehouseId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Product ID must be a positive integer")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be non-negative")]
        public int Quantity { get; set; }

        // Navigation properties (optional, for ORM scenarios)
        public Warehouse? Warehouse { get; set; }
        public Product? Product { get; set; }
    }
}