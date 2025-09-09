using SIOMS.Data.Interfaces;
using SIOMS.Models;
using SIOMS.Services.Interfaces;

namespace SIOMS.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        }

        public async Task<ApiResponse<PlaceOrderResponse>> ConfirmOrder(int orderId)
        {
            try
            {
                // Validate order ID
                if (orderId <= 0)
                {
                    return new ApiResponse<PlaceOrderResponse>
                    {
                        Success = false,
                        Message = "Order ID must be greater than 0",
                        Data = null
                    };
                }

                // Update order status to Confirmed (statusId = 2)
                var updateResult = await _orderRepository.UpdateOrderStatusAsync(orderId, 2);

                if (updateResult)
                {
                    return new ApiResponse<PlaceOrderResponse>
                    {
                        Success = true,
                        Message = "Order confirmed successfully",
                        Data = new PlaceOrderResponse { OrderId = orderId.ToString() }
                    };
                }
                else
                {
                    return new ApiResponse<PlaceOrderResponse>
                    {
                        Success = false,
                        Message = "Order not found or could not be confirmed",
                        Data = null
                    };
                }
            }
            catch (Exception)
            {
                return new ApiResponse<PlaceOrderResponse>
                {
                    Success = false,
                    Message = "An error occurred while confirming the order",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<PlaceOrderResponse>> RejectOrder(int orderId)
        {
            try
            {
                // Validate order ID
                if (orderId <= 0)
                {
                    return new ApiResponse<PlaceOrderResponse>
                    {
                        Success = false,
                        Message = "Order ID must be greater than 0",
                        Data = null
                    };
                }

                // Use atomic repository method to reject order and restore inventory
                var (success, message) = await _orderRepository.RejectOrderWithInventoryRestoreAsync(orderId);

                return new ApiResponse<PlaceOrderResponse>
                {
                    Success = success,
                    Message = message,
                    Data = success ? new PlaceOrderResponse { OrderId = orderId.ToString() } : null
                };
            }
            catch (Exception)
            {
                return new ApiResponse<PlaceOrderResponse>
                {
                    Success = false,
                    Message = "An error occurred while rejecting the order",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<PlaceOrderResponse>> ShipOrder(int orderId)
        {
            try
            {
                // Validate order ID
                if (orderId <= 0)
                {
                    return new ApiResponse<PlaceOrderResponse>
                    {
                        Success = false,
                        Message = "Order ID must be greater than 0",
                        Data = null
                    };
                }

                // Update order status to Shipped (statusId = 3)
                var updateResult = await _orderRepository.UpdateOrderStatusAsync(orderId, 3);

                if (updateResult)
                {
                    return new ApiResponse<PlaceOrderResponse>
                    {
                        Success = true,
                        Message = "Order shipped successfully",
                        Data = new PlaceOrderResponse { OrderId = orderId.ToString() }
                    };
                }
                else
                {
                    return new ApiResponse<PlaceOrderResponse>
                    {
                        Success = false,
                        Message = "Order not found or could not be shipped",
                        Data = null
                    };
                }
            }
            catch (Exception)
            {
                return new ApiResponse<PlaceOrderResponse>
                {
                    Success = false,
                    Message = "An error occurred while shipping the order",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<OrderWithItemsDto>>> GetAllOrders(int warehouseId)
        {
            try
            {
                // Validate warehouse ID
                if (warehouseId <= 0)
                {
                    return new ApiResponse<IEnumerable<OrderWithItemsDto>>
                    {
                        Success = false,
                        Message = "Warehouse ID must be greater than 0",
                        Data = new List<OrderWithItemsDto>()
                    };
                }

                // Get all orders from repository using stored procedure
                var allOrders = await _orderRepository.GetAllOrdersAsync(warehouseId);

                // Return the orders
                return new ApiResponse<IEnumerable<OrderWithItemsDto>>
                {
                    Success = true,
                    Message = "Orders retrieved successfully",
                    Data = allOrders ?? new List<OrderWithItemsDto>()
                };
            }
            catch (Exception)
            {
                // Log exception in real implementation
                return new ApiResponse<IEnumerable<OrderWithItemsDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving all orders",
                    Data = new List<OrderWithItemsDto>()
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<OrderWithItemsDto>>> GetPendingOrders(int warehouseId)
        {
            try
            {
                // Validate warehouse ID
                if (warehouseId <= 0)
                {
                    return new ApiResponse<IEnumerable<OrderWithItemsDto>>
                    {
                        Success = false,
                        Message = "Warehouse ID must be greater than 0",
                        Data = new List<OrderWithItemsDto>()
                    };
                }

                // Get pending orders from repository
                var pendingOrders = await _orderRepository.GetPendingOrdersAsync(warehouseId);

                // Return the orders (repository already filters by warehouseId)
                return new ApiResponse<IEnumerable<OrderWithItemsDto>>
                {
                    Success = true,
                    Message = "Pending orders retrieved successfully",
                    Data = pendingOrders ?? new List<OrderWithItemsDto>()
                };
            }
            catch (Exception)
            {
                // Log exception in real implementation
                return new ApiResponse<IEnumerable<OrderWithItemsDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving pending orders",
                    Data = new List<OrderWithItemsDto>()
                };
            }
        }
    }
}
