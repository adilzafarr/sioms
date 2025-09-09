using System.ComponentModel.DataAnnotations;
using SIOMS.Models.Interfaces;

namespace SIOMS.Models
{
    public class Warehouse : IEntity
    {
        [Range(1, int.MaxValue, ErrorMessage = "Warehouse ID must be a positive integer")]
        public int WarehouseId { get; set; }

        /// <summary>
        /// Standardized Id property for IEntity interface - maps to WarehouseId
        /// </summary>
        public int Id
        {
            get => WarehouseId;
            set => WarehouseId = value;
        }

        [Required(ErrorMessage = "Warehouse name is required")]
        [StringLength(255, ErrorMessage = "Warehouse name cannot exceed 255 characters")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Street is required")]
        [StringLength(100, ErrorMessage = "Street cannot exceed 255 characters")]
        public string Street { get; set; } = string.Empty;
        [Required(ErrorMessage = "City is required")]
        [StringLength(100, ErrorMessage = "City cannot exceed 255 characters")]
        public string City { get; set; } = string.Empty;
        [Required(ErrorMessage = "State is required")]
        [StringLength(50, ErrorMessage = "State cannot exceed 255 characters")]
        public string State { get; set; } = string.Empty;
        [Required(ErrorMessage = "Country is required")]
        [StringLength(3, ErrorMessage = "Country cannot exceed 3 characters")]
        public string Country { get; set; } = string.Empty;

    }
}