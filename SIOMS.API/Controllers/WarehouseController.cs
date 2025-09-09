using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SIOMS.Services.Interfaces;
using SIOMS.Models;
using SIOMS.Models.Requests;
using System.ComponentModel.DataAnnotations;
using SIOMS.Utilities;

namespace SIOMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WarehouseController : ControllerBase
    {
        private readonly IWarehouseService _warehouseService;
        private readonly ILogger<WarehouseController> _logger;

        public WarehouseController(IWarehouseService warehouseService, ILogger<WarehouseController> logger)
        {
            _warehouseService = warehouseService ?? throw new ArgumentNullException(nameof(warehouseService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #region Warehouse CRUD Operations

        /// <summary>
        /// Gets all warehouses
        /// </summary>
        /// <returns>List of all warehouses</returns>
        [HttpGet]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<ApiResponse<IEnumerable<Warehouse>>>> GetAllWarehouses()
        {
            try
            {
                _logger.LogInformation("Retrieving all warehouses");

                var response = await _warehouseService.GetAllWarehousesAsync();

                if (response.Success)
                {
                    _logger.LogInformation("Successfully retrieved {Count} warehouses", response.Data?.Count() ?? 0);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to retrieve warehouses: {Message}", response.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving all warehouses");
                return StatusCode(500, new ApiResponse<IEnumerable<Warehouse>>
                {
                    Success = false,
                    Message = "An internal server error occurred while retrieving warehouses",
                    Data = new List<Warehouse>()
                });
            }
        }

        /// <summary>
        /// Gets a warehouse by ID
        /// </summary>
        /// <param name="id">Warehouse ID</param>
        /// <returns>Warehouse details</returns>
        [HttpGet("{id}")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<ApiResponse<Warehouse>>> GetWarehouseById([Range(1, int.MaxValue, ErrorMessage = "Warehouse ID must be a positive integer")] int id)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid warehouse ID provided: {WarehouseId}", id);
                    return BadRequest(new ApiResponse<Warehouse>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID provided",
                        Data = null
                    });
                }

                _logger.LogInformation("Retrieving warehouse with ID: {WarehouseId}", id);

                var response = await _warehouseService.GetWarehouseByIdAsync(id);

                if (response.Success)
                {
                    _logger.LogInformation("Successfully retrieved warehouse with ID: {WarehouseId}", id);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to retrieve warehouse with ID: {WarehouseId}. Reason: {Message}", id, response.Message);
                    if (response.Message.Contains("not found"))
                        return NotFound(response);
                    else
                        return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving warehouse with ID: {WarehouseId}", id);
                return StatusCode(500, new ApiResponse<Warehouse>
                {
                    Success = false,
                    Message = "An internal server error occurred while retrieving the warehouse",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Creates a new warehouse
        /// </summary>
        /// <param name="warehouse">Warehouse details</param>
        /// <returns>Created warehouse</returns>
        [HttpPost]
        [Authorize (Roles = Roles.Admin )]
        public async Task<ActionResult<ApiResponse<Warehouse>>> CreateWarehouse([FromBody] Warehouse warehouse)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid warehouse data provided");
                    return BadRequest(new ApiResponse<Warehouse>
                    {
                        Success = false,
                        Message = "Invalid warehouse data provided",
                        Data = null
                    });
                }

                _logger.LogInformation("Creating new warehouse with name: {Name}", warehouse.Name);

                var response = await _warehouseService.CreateWarehouseAsync(warehouse);

                if (response.Success)
                {
                    _logger.LogInformation("Successfully created warehouse with ID: {WarehouseId} and name: {Name}",
                        response.Data?.WarehouseId, response.Data?.Name);

                    return CreatedAtAction(nameof(GetWarehouseById),
                        new { id = response.Data?.WarehouseId }, response);
                }
                else
                {
                    _logger.LogWarning("Failed to create warehouse with name: {Name}. Reason: {Message}", warehouse?.Name, response.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating warehouse with name: {Name}", warehouse?.Name);
                return StatusCode(500, new ApiResponse<Warehouse>
                {
                    Success = false,
                    Message = "An internal server error occurred while creating the warehouse",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Updates an existing warehouse
        /// </summary>
        /// <param name="id">Warehouse ID</param>
        /// <param name="warehouse">Updated warehouse details</param>
        /// <returns>Updated warehouse</returns>
        [HttpPut("{id}")]
        [Authorize (Roles = Roles.Admin )]
        public async Task<ActionResult<ApiResponse<Warehouse>>> UpdateWarehouse([Range(1, int.MaxValue, ErrorMessage = "Warehouse ID must be a positive integer")] int id, [FromBody] Warehouse warehouse)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid warehouse data provided for ID: {WarehouseId}", id);
                    return BadRequest(new ApiResponse<Warehouse>
                    {
                        Success = false,
                        Message = "Invalid warehouse data provided",
                        Data = null
                    });
                }

                _logger.LogInformation("Updating warehouse with ID: {WarehouseId}", id);

                var response = await _warehouseService.UpdateWarehouseAsync(id, warehouse);

                if (response.Success)
                {
                    _logger.LogInformation("Successfully updated warehouse with ID: {WarehouseId}", id);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to update warehouse with ID: {WarehouseId}. Reason: {Message}", id, response.Message);
                    if (response.Message.Contains("not found"))
                        return NotFound(response);
                    else
                        return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating warehouse with ID: {WarehouseId}", id);
                return StatusCode(500, new ApiResponse<Warehouse>
                {
                    Success = false,
                    Message = "An internal server error occurred while updating the warehouse",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Deletes a warehouse
        /// </summary>
        /// <param name="id">Warehouse ID</param>
        /// <returns>Success status</returns>
        [HttpDelete("{id}")]
        [Authorize (Roles = Roles.Admin)]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteWarehouse([Range(1, int.MaxValue, ErrorMessage = "Warehouse ID must be a positive integer")] int id)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid warehouse ID provided: {WarehouseId}", id);
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID provided",
                        Data = false
                    });
                }

                _logger.LogInformation("Deleting warehouse with ID: {WarehouseId}", id);

                var response = await _warehouseService.DeleteWarehouseAsync(id);

                if (response.Success && response.Data)
                {
                    _logger.LogInformation("Successfully deleted warehouse with ID: {WarehouseId}", id);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to delete warehouse with ID: {WarehouseId}. Reason: {Message}", id, response.Message);
                    if (response.Message.Contains("not found"))
                        return NotFound(response);
                    else
                        return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting warehouse with ID: {WarehouseId}", id);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An internal server error occurred while deleting the warehouse",
                    Data = false
                });
            }
        }

        #endregion

        #region Inventory Operations

        /// <summary>
        /// Gets inventory for a specific warehouse
        /// </summary>
        /// <param name="id">Warehouse ID</param>
        /// <returns>Warehouse inventory with product details</returns>
        [HttpGet("{id}/inventory")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<ApiResponse<IEnumerable<WarehouseInventoryDto>>>> GetWarehouseInventory([Range(1, int.MaxValue, ErrorMessage = "Warehouse ID must be a positive integer")] int id)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid warehouse ID provided: {WarehouseId}", id);
                    return BadRequest(new ApiResponse<IEnumerable<WarehouseInventoryDto>>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID provided",
                        Data = new List<WarehouseInventoryDto>()
                    });
                }

                _logger.LogInformation("Retrieving inventory for warehouse with ID: {WarehouseId}", id);

                var response = await _warehouseService.GetWarehouseInventoryAsync(id);

                if (response.Success)
                {
                    _logger.LogInformation("Successfully retrieved {Count} inventory items for warehouse ID: {WarehouseId}",
                        response.Data?.Count() ?? 0, id);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to retrieve inventory for warehouse ID: {WarehouseId}. Reason: {Message}", id, response.Message);
                    if (response.Message.Contains("not found"))
                        return NotFound(response);
                    else
                        return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving inventory for warehouse ID: {WarehouseId}", id);
                return StatusCode(500, new ApiResponse<IEnumerable<WarehouseInventoryDto>>
                {
                    Success = false,
                    Message = "An internal server error occurred while retrieving warehouse inventory",
                    Data = new List<WarehouseInventoryDto>()
                });
            }
        }

        /// <summary>
        /// Gets inventory for all warehouses
        /// </summary>
        /// <returns>All warehouses inventory with product details</returns>
        [HttpGet("inventory")]
        [Authorize (Roles = Roles.Admin )]
        public async Task<ActionResult<ApiResponse<IEnumerable<WarehouseInventoryDto>>>> GetAllWarehousesInventory()
        {
            try
            {
                _logger.LogInformation("Retrieving inventory for all warehouses");

                var response = await _warehouseService.GetAllWarehousesInventoryAsync();

                if (response.Success)
                {
                    _logger.LogInformation("Successfully retrieved {Count} total inventory items across all warehouses",
                        response.Data?.Count() ?? 0);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to retrieve inventory for all warehouses: {Message}", response.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving inventory for all warehouses");
                return StatusCode(500, new ApiResponse<IEnumerable<WarehouseInventoryDto>>
                {
                    Success = false,
                    Message = "An internal server error occurred while retrieving all warehouses inventory",
                    Data = new List<WarehouseInventoryDto>()
                });
            }
        }

        /// <summary>
        /// Gets stock for a specific product in a warehouse
        /// </summary>
        /// <param name="warehouseId">Warehouse ID</param>
        /// <param name="productId">Product ID</param>
        /// <returns>Warehouse stock details</returns>
        [HttpGet("{warehouseId}/stock/{productId}")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<WarehouseStock>> GetWarehouseStock(
            [Range(1, int.MaxValue, ErrorMessage = "Warehouse ID must be a positive integer")] int warehouseId,
            [Range(1, int.MaxValue, ErrorMessage = "Product ID must be a positive integer")] int productId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid parameters provided. WarehouseId: {WarehouseId}, ProductId: {ProductId}", warehouseId, productId);
                    return BadRequest(ModelState);
                }

                _logger.LogInformation("Retrieving stock for product {ProductId} in warehouse {WarehouseId}",
                    productId, warehouseId);

                var stock = await _warehouseService.GetWarehouseStockAsync(warehouseId, productId);

                if (stock == null)
                {
                    _logger.LogWarning("Stock not found for product {ProductId} in warehouse {WarehouseId}",
                        productId, warehouseId);
                    return NotFound(new { message = "Stock not found for this product in the specified warehouse" });
                }

                _logger.LogInformation("Successfully retrieved stock for product {ProductId} in warehouse {WarehouseId}",
                    productId, warehouseId);
                return Ok(stock);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving stock for product {ProductId} in warehouse {WarehouseId}",
                    productId, warehouseId);
                return StatusCode(500, new { message = "An internal server error occurred while retrieving warehouse stock" });
            }
        }

        /// <summary>
        /// Updates stock for a specific product in a warehouse
        /// </summary>
        /// <param name="warehouseId">Warehouse ID</param>
        /// <param name="productId">Product ID</param>
        /// <param name="warehouseStock">Updated stock details</param>
        /// <returns>Updated warehouse stock</returns>
        [HttpPut("{warehouseId}/stock/{productId}")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<WarehouseStock>> UpdateWarehouseStock(
            [Range(1, int.MaxValue, ErrorMessage = "Warehouse ID must be a positive integer")] int warehouseId,
            [Range(1, int.MaxValue, ErrorMessage = "Product ID must be a positive integer")] int productId,
            [FromBody] WarehouseStock warehouseStock)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid warehouse stock data provided");
                    return BadRequest(ModelState);
                }

                _logger.LogInformation("Updating stock for product {ProductId} in warehouse {WarehouseId} to quantity {Quantity}",
                    productId, warehouseId, warehouseStock.Quantity);

                var updatedStock = await _warehouseService.UpdateWarehouseStockAsync(warehouseStock);

                _logger.LogInformation("Successfully updated stock for product {ProductId} in warehouse {WarehouseId}",
                    productId, warehouseId);
                return Ok(updatedStock);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid warehouse stock data: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Business rule violation: {Message}", ex.Message);
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating stock for product {ProductId} in warehouse {WarehouseId}",
                    productId, warehouseId);
                return StatusCode(500, new { message = "An internal server error occurred while updating warehouse stock" });
            }
        }

        /// <summary>
        /// Gets low stock items for a warehouse
        /// </summary>
        /// <param name="id">Warehouse ID</param>
        /// <returns>List of low stock items</returns>
        [HttpGet("{id}/low-stock")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<ApiResponse<IEnumerable<WarehouseStock>>>> GetLowStockItems([Range(1, int.MaxValue, ErrorMessage = "Warehouse ID must be a positive integer")] int id)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid warehouse ID provided: {WarehouseId}", id);
                    return BadRequest(new ApiResponse<IEnumerable<WarehouseStock>>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID provided",
                        Data = new List<WarehouseStock>()
                    });
                }

                _logger.LogInformation("Retrieving low stock items for warehouse with ID: {WarehouseId}", id);

                var response = await _warehouseService.GetLowStockItemsAsync(id);

                if (response.Success)
                {
                    _logger.LogInformation("Successfully retrieved {Count} low stock items for warehouse ID: {WarehouseId}",
                        response.Data?.Count() ?? 0, id);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to retrieve low stock items for warehouse ID: {WarehouseId}. Reason: {Message}", id, response.Message);
                    if (response.Message.Contains("not found"))
                        return NotFound(response);
                    else
                        return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving low stock items for warehouse ID: {WarehouseId}", id);
                return StatusCode(500, new ApiResponse<IEnumerable<WarehouseStock>>
                {
                    Success = false,
                    Message = "An internal server error occurred while retrieving low stock items",
                    Data = new List<WarehouseStock>()
                });
            }
        }

        #endregion

        #region Stock Management

        /// <summary>
        /// Adds stock to a warehouse for a specific product
        /// </summary>
        /// <param name="warehouseId">Warehouse ID</param>
        /// <param name="productId">Product ID</param>
        /// <param name="quantity">Quantity to add</param>
        /// <returns>Success status</returns>
        [HttpPost("{warehouseId}/stock/{productId}/add")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<ApiResponse<bool>>> AddStock(
            [Range(1, int.MaxValue, ErrorMessage = "Warehouse ID must be a positive integer")] int warehouseId,
            [Range(1, int.MaxValue, ErrorMessage = "Product ID must be a positive integer")] int productId,
            [FromBody] QuantityRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid parameters provided. WarehouseId: {WarehouseId}, ProductId: {ProductId}", warehouseId, productId);
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid parameters provided",
                        Data = false
                    });
                }

                _logger.LogInformation("Adding {Quantity} stock for product {ProductId} in warehouse {WarehouseId}",
                    request.Quantity, productId, warehouseId);

                var response = await _warehouseService.AddStockAsync(warehouseId, productId, request.Quantity);

                if (response.Success && response.Data)
                {
                    _logger.LogInformation("Successfully added {Quantity} stock for product {ProductId} in warehouse {WarehouseId}",
                        request.Quantity, productId, warehouseId);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to add stock for product {ProductId} in warehouse {WarehouseId}. Reason: {Message}",
                        productId, warehouseId, response.Message);
                    if (response.Message.Contains("not found"))
                        return NotFound(response);
                    else
                        return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding stock for product {ProductId} in warehouse {WarehouseId}",
                    productId, warehouseId);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An internal server error occurred while adding stock",
                    Data = false
                });
            }
        }

        /// <summary>
        /// Removes stock from a warehouse for a specific product
        /// </summary>
        /// <param name="warehouseId">Warehouse ID</param>
        /// <param name="productId">Product ID</param>
        /// <param name="quantity">Quantity to remove</param>
        /// <returns>Success status</returns>
        [HttpPost("{warehouseId}/stock/{productId}/remove")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<ApiResponse<bool>>> RemoveStock(
            [Range(1, int.MaxValue, ErrorMessage = "Warehouse ID must be a positive integer")] int warehouseId,
            [Range(1, int.MaxValue, ErrorMessage = "Product ID must be a positive integer")] int productId,
            [FromBody] QuantityRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid parameters provided. WarehouseId: {WarehouseId}, ProductId: {ProductId}", warehouseId, productId);
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid parameters provided",
                        Data = false
                    });
                }

                _logger.LogInformation("Removing {Quantity} stock for product {ProductId} from warehouse {WarehouseId}",
                    request.Quantity, productId, warehouseId);

                var response = await _warehouseService.RemoveStockAsync(warehouseId, productId, request.Quantity);

                if (response.Success && response.Data)
                {
                    _logger.LogInformation("Successfully removed {Quantity} stock for product {ProductId} from warehouse {WarehouseId}",
                        request.Quantity, productId, warehouseId);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to remove stock for product {ProductId} from warehouse {WarehouseId}. Reason: {Message}",
                        productId, warehouseId, response.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while removing stock for product {ProductId} from warehouse {WarehouseId}",
                    productId, warehouseId);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An internal server error occurred while removing stock",
                    Data = false
                });
            }
        }

        /// <summary>
        /// Gets total stock for a product across all warehouses
        /// </summary>
        /// <param name="productId">Product ID</param>
        /// <returns>Total stock quantity</returns>
        [HttpGet("stock/product/{productId}/total")]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<ApiResponse<int>>> GetTotalStockForProduct([Range(1, int.MaxValue, ErrorMessage = "Product ID must be a positive integer")] int productId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid product ID provided: {ProductId}", productId);
                    return BadRequest(new ApiResponse<int>
                    {
                        Success = false,
                        Message = "Invalid product ID provided",
                        Data = 0
                    });
                }

                _logger.LogInformation("Retrieving total stock for product {ProductId}", productId);

                var response = await _warehouseService.GetTotalStockForProductAsync(productId);

                if (response.Success)
                {
                    _logger.LogInformation("Successfully retrieved total stock {TotalStock} for product {ProductId}",
                        response.Data, productId);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to retrieve total stock for product {ProductId}. Reason: {Message}", productId, response.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving total stock for product {ProductId}", productId);
                return StatusCode(500, new ApiResponse<int>
                {
                    Success = false,
                    Message = "An internal server error occurred while retrieving total stock",
                    Data = 0
                });
            }
        }

        #endregion
    }
}