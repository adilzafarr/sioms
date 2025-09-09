using System.ComponentModel;
using SIOMS.Models;

namespace SIOMS.Services.Interfaces
{
    public interface ICustomerService
    {
        /// <summary>
        /// Adds a product to cart and checks if the desired quantity is available
        /// </summary>
        /// <param name="request">Add to cart request containing SKU and quantity</param>
        /// <returns>Response indicating success, availability, and any error messages</returns>
        Task<ApiResponse<AddToCartResponse>> AddProductToCart(CartProductDto request);

        /// <summary>
        /// Places an order with the provided cart items
        /// </summary>
        /// <param name="cart">Cart containing list of products and quantities to order</param>
        /// <returns>Response indicating success, order details, and any error messages</returns>
        Task<ApiResponse<PlaceOrderResponse>> PlaceOrder(CartDto cart);
    }
}