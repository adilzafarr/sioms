using SIOMS.Models;

namespace SIOMS.Data.Interfaces
{
    public interface IWarehouseRepository : IBaseRepository<Warehouse>
    {
        // Warehouse CRUD operations - some inherited from IBaseRepository
        /// <summary>
        /// Retrieves all warehouses - inherited from IBaseRepository as GetAllAsync
        /// </summary>
        Task<IEnumerable<Warehouse>> GetAllWarehousesAsync();
        
        /// <summary>
        /// Retrieves a warehouse by ID - inherited from IBaseRepository as GetByIdAsync
        /// </summary>
        Task<Warehouse?> GetWarehouseByIdAsync(int warehouseId);
        
        /// <summary>
        /// Creates a new warehouse - inherited from IBaseRepository as CreateAsync
        /// </summary>
        Task<Warehouse> CreateWarehouseAsync(Warehouse warehouse);
        
        Task<Warehouse> UpdateWarehouseAsync(Warehouse warehouse);
        Task<bool> DeleteWarehouseAsync(int warehouseId);
        
        /// <summary>
        /// Checks if warehouse exists - inherited from IBaseRepository as ExistsAsync
        /// </summary>
        Task<bool> WarehouseExistsAsync(int warehouseId);

        // Inventory operations
        Task<IEnumerable<WarehouseInventoryDto>> GetWarehouseInventoryAsync(int warehouseId);
        Task<IEnumerable<WarehouseInventoryDto>> GetAllWarehousesInventoryAsync();
        Task<WarehouseStock?> GetWarehouseStockAsync(int warehouseId, int productId);
        Task<WarehouseStock> UpdateWarehouseStockAsync(WarehouseStock warehouseStock);
        Task<bool> DeleteWarehouseStockAsync(int warehouseId, int productId);
        
        // Stock management
        Task<bool> AddStockAsync(int warehouseId, int productId, int quantity);
        Task<bool> RemoveStockAsync(int warehouseId, int productId, int quantity);
        Task<int> GetTotalStockForProductAsync(int productId);
        Task<IEnumerable<WarehouseStock>> GetLowStockItemsAsync(int warehouseId);
    }
}