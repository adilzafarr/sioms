using System.ComponentModel.DataAnnotations;
using SIOMS.Models.Interfaces;

namespace SIOMS.Models
{
    public class Product : IEntity
    {
        public int ProductId { get; set; }

        /// <summary>
        /// Standardized Id property for IEntity interface - maps to ProductId
        /// </summary>
        public int Id
        {
            get => ProductId;
            set => ProductId = value;
        }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(255, ErrorMessage = "Product name cannot exceed 255 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "SKU is required")]
        [StringLength(100, ErrorMessage = "SKU cannot exceed 100 characters")]
        public string Sku { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Reorder level is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Reorder level must be non-negative")]
        public int ReorderLevel { get; set; } = 10;
    }
}