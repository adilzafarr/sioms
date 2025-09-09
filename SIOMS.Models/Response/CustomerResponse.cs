namespace SIOMS.Models
{
    /// <summary>
    /// Response model for add to cart operations
    /// </summary>
    public class AddToCartResponse
    {
        public bool Available { get; set; }
    }

    /// <summary>
    /// Response model for place order operations
    /// </summary>
    public class PlaceOrderResponse
    {
        public string? OrderId { get; set; }
    }
}