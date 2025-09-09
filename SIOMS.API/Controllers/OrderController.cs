using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SIOMS.Services.Interfaces;
using SIOMS.Models;
using SIOMS.Utilities;

namespace SIOMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets all pending orders for a specific warehouse
        /// </summary>
        /// <param name="warehouseId">The ID of the warehouse to get pending orders for</param>
        /// <returns>List of pending orders with their items</returns>
        [HttpGet("pending/{warehouseId}")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager+","+Roles.Sales)]
        public async Task<ActionResult<ApiResponse<IEnumerable<OrderWithItemsDto>>>> GetPendingOrders(int warehouseId)
        {
            try
            {
                _logger.LogInformation("Get pending orders request received for warehouse ID: {WarehouseId}", warehouseId);

                var response = await _orderService.GetPendingOrders(warehouseId);

                if (response.Success)
                {
                    _logger.LogInformation("Retrieved {Count} pending orders for warehouse ID: {WarehouseId}",
                        response.Data?.Count() ?? 0, warehouseId);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to retrieve pending orders for warehouse ID: {WarehouseId}. Error: {Message}",
                        warehouseId, response.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while retrieving pending orders for warehouse ID: {WarehouseId}", warehouseId);
                return StatusCode(500, new ApiResponse<IEnumerable<OrderWithItemsDto>>
                {
                    Success = false,
                    Message = "An internal server error occurred while processing the request",
                    Data = new List<OrderWithItemsDto>()
                });
            }
        }

        /// <summary>
        /// Gets all orders for a specific warehouse
        /// </summary>
        /// <param name="warehouseId">The ID of the warehouse to get all orders for</param>
        /// <returns>List of all orders with their items</returns>
        [HttpGet("all/{warehouseId}")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager+","+Roles.Sales)]
        public async Task<ActionResult<ApiResponse<IEnumerable<OrderWithItemsDto>>>> GetAllOrders(int warehouseId)
        {
            try
            {
                _logger.LogInformation("Get all orders request received for warehouse ID: {WarehouseId}", warehouseId);

                var response = await _orderService.GetAllOrders(warehouseId);

                if (response.Success)
                {
                    _logger.LogInformation("Retrieved {Count} orders for warehouse ID: {WarehouseId}",
                        response.Data?.Count() ?? 0, warehouseId);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to retrieve all orders for warehouse ID: {WarehouseId}. Error: {Message}",
                        warehouseId, response.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while retrieving all orders for warehouse ID: {WarehouseId}", warehouseId);
                return StatusCode(500, new ApiResponse<IEnumerable<OrderWithItemsDto>>
                {
                    Success = false,
                    Message = "An internal server error occurred while processing the request",
                    Data = new List<OrderWithItemsDto>()
                });
            }
        }

        /// <summary>
        /// Confirms an order by updating its status
        /// </summary>
        /// <param name="orderId">The ID of the order to confirm</param>
        /// <returns>Result of the confirm operation</returns>
        [HttpPut("confirm/{orderId}")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<ApiResponse<PlaceOrderResponse>>> ConfirmOrder(int orderId)
        {
            try
            {
                _logger.LogInformation("Confirm order request received for order ID: {OrderId}", orderId);

                var result = await _orderService.ConfirmOrder(orderId);

                if (result.Success)
                {
                    _logger.LogInformation("Order {OrderId} confirmed successfully", orderId);
                    return Ok(result);
                }
                else
                {
                    _logger.LogWarning("Failed to confirm order {OrderId}: {Message}", orderId, result.Message);
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while confirming order ID: {OrderId}", orderId);
                return StatusCode(500, new ApiResponse<PlaceOrderResponse>
                {
                    Success = false,
                    Message = "An internal server error occurred while processing the request",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Rejects an order and restores inventory to warehouse stock
        /// </summary>
        /// <param name="orderId">The ID of the order to reject</param>
        /// <returns>Result of the reject operation</returns>
        [HttpPut("reject/{orderId}")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<ApiResponse<PlaceOrderResponse>>> RejectOrder(int orderId)
        {
            try
            {
                _logger.LogInformation("Reject order request received for order ID: {OrderId}", orderId);

                var result = await _orderService.RejectOrder(orderId);

                if (result.Success)
                {
                    _logger.LogInformation("Order {OrderId} rejected successfully and inventory restored", orderId);
                    return Ok(result);
                }
                else
                {
                    _logger.LogWarning("Failed to reject order {OrderId}: {Message}", orderId, result.Message);
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while rejecting order ID: {OrderId}", orderId);
                return StatusCode(500, new ApiResponse<PlaceOrderResponse>
                {
                    Success = false,
                    Message = "An internal server error occurred while processing the request",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Ships an order by updating its status
        /// </summary>
        /// <param name="orderId">The ID of the order to ship</param>
        /// <returns>Result of the ship operation</returns>
        [HttpPut("ship/{orderId}")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<ApiResponse<PlaceOrderResponse>>> ShipOrder(int orderId)
        {
            try
            {
                _logger.LogInformation("Ship order request received for order ID: {OrderId}", orderId);

                var result = await _orderService.ShipOrder(orderId);

                if (result.Success)
                {
                    _logger.LogInformation("Order {OrderId} shipped successfully", orderId);
                    return Ok(result);
                }
                else
                {
                    _logger.LogWarning("Failed to ship order {OrderId}: {Message}", orderId, result.Message);
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while shipping order ID: {OrderId}", orderId);
                return StatusCode(500, new ApiResponse<PlaceOrderResponse>
                {
                    Success = false,
                    Message = "An internal server error occurred while processing the request",
                    Data = null
                });
            }
        }
    }
}