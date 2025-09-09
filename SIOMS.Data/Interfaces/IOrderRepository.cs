using SIOMS.Models;

namespace SIOMS.Data.Interfaces
{
    public interface IOrderRepository
    {
        /// <summary>
        /// Gets all pending orders for a specific warehouse
        /// </summary>
        /// <param name="warehouseId">The warehouse ID to filter orders</param>
        /// <returns>List of pending orders with their items</returns>
        Task<IEnumerable<OrderWithItemsDto>> GetPendingOrdersAsync(int warehouseId);

        /// <summary>
        /// Gets all orders for a specific warehouse using stored procedure
        /// </summary>
        /// <param name="warehouseId">The warehouse ID to filter orders</param>
        /// <returns>List of all orders with their items</returns>
        Task<IEnumerable<OrderWithItemsDto>> GetAllOrdersAsync(int warehouseId);

        /// <summary>
        /// Updates the status of an order
        /// </summary>
        /// <param name="orderId">The order ID to update</param>
        /// <param name="statusId">The new status ID</param>
        /// <returns>True if update was successful, false otherwise</returns>
        Task<bool> UpdateOrderStatusAsync(int orderId, int statusId);

        /// <summary>
        /// Gets all items for a specific order
        /// </summary>
        /// <param name="orderId">The order ID to get items for</param>
        /// <returns>List of order items with product and quantity information</returns>
        Task<IEnumerable<OrderWithItemsDto>> GetOrderItemsAsync(int orderId);

        /// <summary>
        /// Atomically rejects an order and restores inventory in a single transaction
        /// </summary>
        /// <param name="orderId">The order ID to reject</param>
        /// <returns>Tuple containing success status and result message</returns>
        Task<(bool Success, string Message)> RejectOrderWithInventoryRestoreAsync(int orderId);
    }
}