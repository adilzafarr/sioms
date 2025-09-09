using SIOMS.Models;

namespace SIOMS.Data.Interfaces
{
    public interface ICustomerRepository
    {
        /// <summary>
        /// Checks if a product with the specified SKU has sufficient stock available
        /// </summary>
        /// <param name="sku">Product SKU</param>
        /// <param name="quantity">Required quantity</param>
        /// <returns>True if sufficient stock is available, false otherwise</returns>
        Task<bool> IsProductAvailableBySKUAsync(string sku, int quantity);

        /// <summary>
        /// Checks if all products in the cart have sufficient stock available
        /// </summary>
        /// <param name="cartItems">List of cart items to check</param>
        /// <returns>True if all items have sufficient stock, false otherwise</returns>
        Task<bool> AreProductsAvailableAsync(List<CartProductDto> cartItems);

        /// <summary>
        /// Processes an order by reducing stock for all cart items
        /// </summary>
        /// <param name="cart">Cart containing customer ID and list of cart items to process</param>
        /// <returns>Order ID if order was processed successfully, null otherwise</returns>
        Task<int?> ProcessOrderAsync(CartDto cart);

        /// <summary>
        /// Gets the product ID for a given SKU
        /// </summary>
        /// <param name="sku">Product SKU</param>
        /// <returns>Product ID if found, null otherwise</returns>
        Task<int?> GetProductIdBySKUAsync(string sku);
    }
}