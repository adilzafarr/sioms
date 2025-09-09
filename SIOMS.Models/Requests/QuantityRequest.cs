using System.ComponentModel.DataAnnotations;

namespace SIOMS.Models.Requests
{
    public class QuantityRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be a positive integer")]
        public int Quantity { get; set; }
    }
}