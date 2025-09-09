using SIOMS.Models;

namespace SIOMS.Services.Interfaces
{
    public interface IWarehouseService
    {
        // Warehouse CRUD operations
        Task<ApiResponse<IEnumerable<Warehouse>>> GetAllWarehousesAsync();
        Task<ApiResponse<Warehouse>> GetWarehouseByIdAsync(int warehouseId);
        Task<ApiResponse<Warehouse>> CreateWarehouseAsync(Warehouse warehouse);
        Task<ApiResponse<Warehouse>> UpdateWarehouseAsync(int id, Warehouse warehouse);
        Task<ApiResponse<bool>> DeleteWarehouseAsync(int warehouseId);

        // Inventory operations
        Task<ApiResponse<IEnumerable<WarehouseInventoryDto>>> GetWarehouseInventoryAsync(int warehouseId);
        Task<ApiResponse<IEnumerable<WarehouseInventoryDto>>> GetAllWarehousesInventoryAsync();
        Task<ApiResponse<WarehouseStock>> GetWarehouseStockAsync(int warehouseId, int productId);
        Task<ApiResponse<WarehouseStock>> UpdateWarehouseStockAsync(WarehouseStock warehouseStock);
        Task<ApiResponse<bool>> DeleteWarehouseStockAsync(int warehouseId, int productId);
        
        // Stock management
        Task<ApiResponse<bool>> AddStockAsync(int warehouseId, int productId, int quantity);
        Task<ApiResponse<bool>> RemoveStockAsync(int warehouseId, int productId, int quantity);
        Task<ApiResponse<int>> GetTotalStockForProductAsync(int productId);
        Task<ApiResponse<IEnumerable<WarehouseStock>>> GetLowStockItemsAsync(int warehouseId);
    }
}