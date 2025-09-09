namespace SIOMS.Models
{
    public class CartDto
    {
        public int customerId { get; set; }
        public List<CartProductDto> CartItems { get; set; } = new List<CartProductDto>();
    }
}