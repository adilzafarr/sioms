using SIOMS.Models;

namespace SIOMS.Services.Interfaces
{
    public interface IOrderService
    {
        Task<ApiResponse<PlaceOrderResponse>> ConfirmOrder(int orderId); // set status to confirmed
        Task<ApiResponse<PlaceOrderResponse>> RejectOrder(int orderId); // refill warehouses with order items
        Task<ApiResponse<PlaceOrderResponse>> ShipOrder(int ordearId); // set status to shipped
        Task<ApiResponse<IEnumerable<OrderWithItemsDto>>> GetAllOrders(int warehouseId);
        Task<ApiResponse<IEnumerable<OrderWithItemsDto>>> GetPendingOrders(int warehouseId);
    }
}