using SIOMS.Services.Interfaces;
using SIOMS.Data.Interfaces;
using SIOMS.Models;

namespace SIOMS.Services.Implementations
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IWarehouseRepository _warehouseRepository;

        public WarehouseService(IWarehouseRepository warehouseRepository)
        {
            _warehouseRepository = warehouseRepository ?? throw new ArgumentNullException(nameof(warehouseRepository));
        }

        #region Warehouse CRUD Operations

        public async Task<ApiResponse<IEnumerable<Warehouse>>> GetAllWarehousesAsync()
        {
            try
            {
                var warehouses = await _warehouseRepository.GetAllWarehousesAsync();
                return new ApiResponse<IEnumerable<Warehouse>>
                {
                    Success = true,
                    Message = "Warehouses retrieved successfully",
                    Data = warehouses
                };
            }
            catch (Exception)
            {
                return new ApiResponse<IEnumerable<Warehouse>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving warehouses",
                    Data = new List<Warehouse>()
                };
            }
        }

        public async Task<ApiResponse<Warehouse>> GetWarehouseByIdAsync(int warehouseId)
        {
            try
            {
                if (warehouseId <= 0)
                {
                    return new ApiResponse<Warehouse>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID",
                        Data = null
                    };
                }

                var warehouse = await _warehouseRepository.GetWarehouseByIdAsync(warehouseId);
                if (warehouse == null)
                {
                    return new ApiResponse<Warehouse>
                    {
                        Success = false,
                        Message = "Warehouse not found",
                        Data = null
                    };
                }

                return new ApiResponse<Warehouse>
                {
                    Success = true,
                    Message = "Warehouse retrieved successfully",
                    Data = warehouse
                };
            }
            catch (Exception)
            {
                return new ApiResponse<Warehouse>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the warehouse",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<Warehouse>> CreateWarehouseAsync(Warehouse warehouse)
        {
            try
            {
                // Basic null check - ModelState handles field validation
                if (warehouse == null)
                {
                    return new ApiResponse<Warehouse>
                    {
                        Success = false,
                        Message = "Warehouse data is required",
                        Data = null
                    };
                }

                // Business logic: Check for duplicate warehouse names (example business rule)
                // This is actual business logic, not validation duplication
                
                var createdWarehouse = await _warehouseRepository.CreateWarehouseAsync(warehouse);
                return new ApiResponse<Warehouse>
                {
                    Success = true,
                    Message = "Warehouse created successfully",
                    Data = createdWarehouse
                };
            }
            catch (Exception)
            {
                return new ApiResponse<Warehouse>
                {
                    Success = false,
                    Message = "An error occurred while creating the warehouse",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<Warehouse>> UpdateWarehouseAsync(int id, Warehouse warehouse)
        {
            try
            {
                // Basic null check - ModelState handles field validation
                if (warehouse == null)
                {
                    return new ApiResponse<Warehouse>
                    {
                        Success = false,
                        Message = "Warehouse data is required",
                        Data = null
                    };
                }

                // Business logic: ID mismatch validation (moved from controller)
                if (warehouse.WarehouseId != id)
                {
                    return new ApiResponse<Warehouse>
                    {
                        Success = false,
                        Message = "Warehouse ID in URL does not match the ID in the request body",
                        Data = null
                    };
                }

                // Business logic: Check if warehouse exists
                if (!await _warehouseRepository.WarehouseExistsAsync(warehouse.WarehouseId))
                {
                    return new ApiResponse<Warehouse>
                    {
                        Success = false,
                        Message = "Warehouse not found",
                        Data = null
                    };
                }

                var updatedWarehouse = await _warehouseRepository.UpdateWarehouseAsync(warehouse);
                return new ApiResponse<Warehouse>
                {
                    Success = true,
                    Message = "Warehouse updated successfully",
                    Data = updatedWarehouse
                };
            }
            catch (Exception)
            {
                return new ApiResponse<Warehouse>
                {
                    Success = false,
                    Message = "An error occurred while updating the warehouse",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<bool>> DeleteWarehouseAsync(int warehouseId)
        {
            try
            {
                if (warehouseId <= 0)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID",
                        Data = false
                    };
                }

                // Business logic: Check if warehouse exists
                if (!await _warehouseRepository.WarehouseExistsAsync(warehouseId))
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Warehouse not found",
                        Data = false
                    };
                }

                // Business logic: Check if warehouse has active inventory (example business rule)
                // This would be actual business logic validation
                
                var deleted = await _warehouseRepository.DeleteWarehouseAsync(warehouseId);
                return new ApiResponse<bool>
                {
                    Success = deleted,
                    Message = deleted ? "Warehouse deleted successfully" : "Failed to delete warehouse",
                    Data = deleted
                };
            }
            catch (Exception)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while deleting the warehouse",
                    Data = false
                };
            }
        }

        #endregion

        #region Inventory Operations

        public async Task<ApiResponse<IEnumerable<WarehouseInventoryDto>>> GetWarehouseInventoryAsync(int warehouseId)
        {
            try
            {
                if (warehouseId <= 0)
                {
                    return new ApiResponse<IEnumerable<WarehouseInventoryDto>>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID",
                        Data = new List<WarehouseInventoryDto>()
                    };
                }

                // Business logic: Check if warehouse exists
                if (!await _warehouseRepository.WarehouseExistsAsync(warehouseId))
                {
                    return new ApiResponse<IEnumerable<WarehouseInventoryDto>>
                    {
                        Success = false,
                        Message = "Warehouse not found",
                        Data = new List<WarehouseInventoryDto>()
                    };
                }

                var inventory = await _warehouseRepository.GetWarehouseInventoryAsync(warehouseId);
                return new ApiResponse<IEnumerable<WarehouseInventoryDto>>
                {
                    Success = true,
                    Message = "Warehouse inventory retrieved successfully",
                    Data = inventory
                };
            }
            catch (Exception)
            {
                return new ApiResponse<IEnumerable<WarehouseInventoryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving warehouse inventory",
                    Data = new List<WarehouseInventoryDto>()
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<WarehouseInventoryDto>>> GetAllWarehousesInventoryAsync()
        {
            try
            {
                var inventory = await _warehouseRepository.GetAllWarehousesInventoryAsync();
                return new ApiResponse<IEnumerable<WarehouseInventoryDto>>
                {
                    Success = true,
                    Message = "All warehouses inventory retrieved successfully",
                    Data = inventory
                };
            }
            catch (Exception)
            {
                return new ApiResponse<IEnumerable<WarehouseInventoryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving all warehouses inventory",
                    Data = new List<WarehouseInventoryDto>()
                };
            }
        }

        public async Task<ApiResponse<WarehouseStock>> GetWarehouseStockAsync(int warehouseId, int productId)
        {
            try
            {
                if (warehouseId <= 0 || productId <= 0)
                {
                    return new ApiResponse<WarehouseStock>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID or product ID",
                        Data = null
                    };
                }

                var stock = await _warehouseRepository.GetWarehouseStockAsync(warehouseId, productId);
                if (stock == null)
                {
                    return new ApiResponse<WarehouseStock>
                    {
                        Success = false,
                        Message = "Warehouse stock not found",
                        Data = null
                    };
                }

                return new ApiResponse<WarehouseStock>
                {
                    Success = true,
                    Message = "Warehouse stock retrieved successfully",
                    Data = stock
                };
            }
            catch (Exception)
            {
                return new ApiResponse<WarehouseStock>
                {
                    Success = false,
                    Message = "An error occurred while retrieving warehouse stock",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<WarehouseStock>> UpdateWarehouseStockAsync(WarehouseStock warehouseStock)
        {
            try
            {
                // Basic null check - ModelState handles field validation
                if (warehouseStock == null)
                {
                    return new ApiResponse<WarehouseStock>
                    {
                        Success = false,
                        Message = "Warehouse stock data is required",
                        Data = null
                    };
                }

                // Business logic: Check if warehouse exists
                if (!await _warehouseRepository.WarehouseExistsAsync(warehouseStock.WarehouseId))
                {
                    return new ApiResponse<WarehouseStock>
                    {
                        Success = false,
                        Message = "Warehouse not found",
                        Data = null
                    };
                }

                var updatedStock = await _warehouseRepository.UpdateWarehouseStockAsync(warehouseStock);
                return new ApiResponse<WarehouseStock>
                {
                    Success = true,
                    Message = "Warehouse stock updated successfully",
                    Data = updatedStock
                };
            }
            catch (Exception)
            {
                return new ApiResponse<WarehouseStock>
                {
                    Success = false,
                    Message = "An error occurred while updating warehouse stock",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<bool>> DeleteWarehouseStockAsync(int warehouseId, int productId)
        {
            try
            {
                if (warehouseId <= 0 || productId <= 0)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID or product ID",
                        Data = false
                    };
                }

                var deleted = await _warehouseRepository.DeleteWarehouseStockAsync(warehouseId, productId);
                return new ApiResponse<bool>
                {
                    Success = deleted,
                    Message = deleted ? "Warehouse stock deleted successfully" : "Failed to delete warehouse stock",
                    Data = deleted
                };
            }
            catch (Exception)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while deleting warehouse stock",
                    Data = false
                };
            }
        }

        #endregion

        #region Stock Management

        public async Task<ApiResponse<bool>> AddStockAsync(int warehouseId, int productId, int quantity)
        {
            try
            {
                if (warehouseId <= 0 || productId <= 0 || quantity <= 0)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID, product ID, or quantity",
                        Data = false
                    };
                }

                // Business logic: Check if warehouse exists
                if (!await _warehouseRepository.WarehouseExistsAsync(warehouseId))
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Warehouse not found",
                        Data = false
                    };
                }

                // Business logic: Additional checks could go here (e.g., product exists, capacity limits)
                
                var added = await _warehouseRepository.AddStockAsync(warehouseId, productId, quantity);
                return new ApiResponse<bool>
                {
                    Success = added,
                    Message = added ? "Stock added successfully" : "Failed to add stock",
                    Data = added
                };
            }
            catch (Exception)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while adding stock",
                    Data = false
                };
            }
        }

        public async Task<ApiResponse<bool>> RemoveStockAsync(int warehouseId, int productId, int quantity)
        {
            try
            {
                if (warehouseId <= 0 || productId <= 0 || quantity <= 0)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID, product ID, or quantity",
                        Data = false
                    };
                }

                // Business logic: Check if warehouse exists
                if (!await _warehouseRepository.WarehouseExistsAsync(warehouseId))
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Warehouse not found",
                        Data = false
                    };
                }

                // Business logic: Check if there's enough stock to remove
                var currentStock = await _warehouseRepository.GetWarehouseStockAsync(warehouseId, productId);
                if (currentStock == null || currentStock.Quantity < quantity)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Insufficient stock to remove",
                        Data = false
                    };
                }

                var removed = await _warehouseRepository.RemoveStockAsync(warehouseId, productId, quantity);
                return new ApiResponse<bool>
                {
                    Success = removed,
                    Message = removed ? "Stock removed successfully" : "Failed to remove stock",
                    Data = removed
                };
            }
            catch (Exception)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while removing stock",
                    Data = false
                };
            }
        }

        public async Task<ApiResponse<int>> GetTotalStockForProductAsync(int productId)
        {
            try
            {
                if (productId <= 0)
                {
                    return new ApiResponse<int>
                    {
                        Success = false,
                        Message = "Invalid product ID",
                        Data = 0
                    };
                }

                var totalStock = await _warehouseRepository.GetTotalStockForProductAsync(productId);
                return new ApiResponse<int>
                {
                    Success = true,
                    Message = "Total stock retrieved successfully",
                    Data = totalStock
                };
            }
            catch (Exception)
            {
                return new ApiResponse<int>
                {
                    Success = false,
                    Message = "An error occurred while retrieving total stock for product",
                    Data = 0
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<WarehouseStock>>> GetLowStockItemsAsync(int warehouseId)
        {
            try
            {
                if (warehouseId <= 0)
                {
                    return new ApiResponse<IEnumerable<WarehouseStock>>
                    {
                        Success = false,
                        Message = "Invalid warehouse ID",
                        Data = new List<WarehouseStock>()
                    };
                }

                // Business logic: Check if warehouse exists
                if (!await _warehouseRepository.WarehouseExistsAsync(warehouseId))
                {
                    return new ApiResponse<IEnumerable<WarehouseStock>>
                    {
                        Success = false,
                        Message = "Warehouse not found",
                        Data = new List<WarehouseStock>()
                    };
                }

                var lowStockItems = await _warehouseRepository.GetLowStockItemsAsync(warehouseId);
                return new ApiResponse<IEnumerable<WarehouseStock>>
                {
                    Success = true,
                    Message = "Low stock items retrieved successfully",
                    Data = lowStockItems
                };
            }
            catch (Exception)
            {
                return new ApiResponse<IEnumerable<WarehouseStock>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving low stock items",
                    Data = new List<WarehouseStock>()
                };
            }
        }

        #endregion
    }
}
