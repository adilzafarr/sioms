using SIOMS.Data.Interfaces;
using SIOMS.Data.Configuration;
using SIOMS.Models;
using SIOMS.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace SIOMS.Data.Repositories
{
    public class WarehouseRepository : BaseRepository<Warehouse>, IWarehouseRepository
    {
        public WarehouseRepository(IConfiguration configuration, IRepositoryConfiguration<Warehouse> repositoryConfiguration)
            : base(configuration, repositoryConfiguration)
        {
        }

        // Implement IBaseRepository methods by delegating to existing methods for backward compatibility
        public new async Task<Warehouse?> GetByIdAsync(int id) => await GetWarehouseByIdAsync(id);
        public new async Task<IEnumerable<Warehouse>> GetAllAsync() => await GetAllWarehousesAsync();
        public new async Task<Warehouse> CreateAsync(Warehouse entity) => await CreateWarehouseAsync(entity);
        public new async Task<bool> ExistsAsync(int id) => await WarehouseExistsAsync(id);

        #region Warehouse CRUD Operations

        public async Task<IEnumerable<Warehouse>> GetAllWarehousesAsync()
        {
            var warehouses = new List<Warehouse>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Warehouse_GetAll", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                warehouses.Add(new Warehouse
                {
                    WarehouseId = reader.GetInt32("warehouseId"),
                    Name = reader.GetString("name"),
                    Street = reader.GetString("street"),
                    City = reader.GetString("city"),
                    State = reader.GetString("state"),
                    Country = reader.GetString("country")
                });
            }

            return warehouses;
        }

        public async Task<Warehouse?> GetWarehouseByIdAsync(int warehouseId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Warehouse_GetById", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@WarehouseId", SqlDbType.Int).Value = warehouseId;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

            if (await reader.ReadAsync())
            {
                return new Warehouse
                {
                    WarehouseId = reader.GetInt32("warehouseId"),
                    Name = reader.GetString("name"),
                    Street = reader.GetString("street"),
                    City = reader.GetString("city"),
                    State = reader.GetString("state"),
                    Country = reader.GetString("country")
                };
            }

            return null;
        }

        public async Task<Warehouse> CreateWarehouseAsync(Warehouse warehouse)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Warehouse_Create", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@Name", SqlDbType.VarChar, 255).Value = warehouse.Name;
            command.Parameters.Add("@Street", SqlDbType.VarChar, 100).Value = warehouse.Street;
            command.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = warehouse.City;
            command.Parameters.Add("@State", SqlDbType.VarChar, 50).Value = warehouse.State;
            command.Parameters.Add("@Country", SqlDbType.VarChar, 3).Value = warehouse.Country;

            await connection.OpenAsync();
            var insertedId = (int)await command.ExecuteScalarAsync();

            warehouse.WarehouseId = insertedId;
            return warehouse;
        }

        public async Task<Warehouse> UpdateWarehouseAsync(Warehouse warehouse)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Warehouse_Update", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@WarehouseId", SqlDbType.Int).Value = warehouse.WarehouseId;
            command.Parameters.Add("@Name", SqlDbType.VarChar, 255).Value = warehouse.Name;
            command.Parameters.Add("@Street", SqlDbType.VarChar, 100).Value = warehouse.Street;
            command.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = warehouse.City;
            command.Parameters.Add("@State", SqlDbType.VarChar, 50).Value = warehouse.State;
            command.Parameters.Add("@Country", SqlDbType.VarChar, 3).Value = warehouse.Country;

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteNonQueryAsync();

            if (rowsAffected == 0)
                throw new InvalidOperationException("Warehouse not found or could not be updated");

            return warehouse;
        }

        public async Task<bool> DeleteWarehouseAsync(int warehouseId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Warehouse_Delete", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@WarehouseId", SqlDbType.Int).Value = warehouseId;

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> WarehouseExistsAsync(int warehouseId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Warehouse_Exists", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@WarehouseId", SqlDbType.Int).Value = warehouseId;

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();

            return result != null && Convert.ToBoolean(result);
        }

        #endregion

        #region Inventory Operations

        public async Task<IEnumerable<WarehouseInventoryDto>> GetWarehouseInventoryAsync(int warehouseId)
        {
            var inventory = new List<WarehouseInventoryDto>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Warehouse_GetInventory", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@WarehouseId", SqlDbType.Int).Value = warehouseId;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                inventory.Add(new WarehouseInventoryDto
                {
                    WarehouseId = reader.GetInt32("warehouseId"),
                    WarehouseName = reader.GetString("warehouseName"),
                    ProductId = reader.GetInt32("productId"),
                    ProductName = reader.GetString("productName"),
                    ProductSku = reader.GetString("productSku"),
                    ProductPrice = reader.GetDecimal("productPrice"),
                    ReorderLevel = reader.GetInt32("reorderLevel"),
                    CurrentStock = reader.GetInt32("currentStock")
                });
            }

            return inventory;
        }

        public async Task<IEnumerable<WarehouseInventoryDto>> GetAllWarehousesInventoryAsync()
        {
            var inventory = new List<WarehouseInventoryDto>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Warehouse_GetAllInventory", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                inventory.Add(new WarehouseInventoryDto
                {
                    WarehouseId = reader.GetInt32("warehouseId"),
                    WarehouseName = reader.GetString("warehouseName"),
                    ProductId = reader.GetInt32("productId"),
                    ProductName = reader.GetString("productName"),
                    ProductSku = reader.GetString("productSku"),
                    ProductPrice = reader.GetDecimal("productPrice"),
                    ReorderLevel = reader.GetInt32("reorderLevel"),
                    CurrentStock = reader.GetInt32("currentStock")
                });
            }

            return inventory;
        }

        public async Task<WarehouseStock?> GetWarehouseStockAsync(int warehouseId, int productId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_WarehouseStock_Get", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@WarehouseId", SqlDbType.Int).Value = warehouseId;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

            if (await reader.ReadAsync())
            {
                return new WarehouseStock
                {
                    WarehouseId = reader.GetInt32("warehouseId"),
                    ProductId = reader.GetInt32("productId"),
                    Quantity = reader.GetInt32("quantity")
                };
            }

            return null;
        }

        public async Task<WarehouseStock> UpdateWarehouseStockAsync(WarehouseStock warehouseStock)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_WarehouseStock_Update", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@WarehouseId", SqlDbType.Int).Value = warehouseStock.WarehouseId;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = warehouseStock.ProductId;
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = warehouseStock.Quantity;

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteNonQueryAsync();

            if (rowsAffected == 0)
                throw new InvalidOperationException("Warehouse stock not found or could not be updated");

            return warehouseStock;
        }

        public async Task<bool> DeleteWarehouseStockAsync(int warehouseId, int productId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_WarehouseStock_Delete", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@WarehouseId", SqlDbType.Int).Value = warehouseId;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        #endregion

        #region Stock Management

        public async Task<bool> AddStockAsync(int warehouseId, int productId, int quantity)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_WarehouseStock_AddStock", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@WarehouseId", SqlDbType.Int).Value = warehouseId;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> RemoveStockAsync(int warehouseId, int productId, int quantity)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_WarehouseStock_RemoveStock", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@WarehouseId", SqlDbType.Int).Value = warehouseId;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<int> GetTotalStockForProductAsync(int productId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Product_GetTotalStock", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();

            return result != null ? Convert.ToInt32(result) : 0;
        }

        public async Task<IEnumerable<WarehouseStock>> GetLowStockItemsAsync(int warehouseId)
        {
            var lowStockItems = new List<WarehouseStock>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Warehouse_GetLowStockItems", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@WarehouseId", SqlDbType.Int).Value = warehouseId;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lowStockItems.Add(new WarehouseStock
                {
                    WarehouseId = reader.GetInt32("warehouseId"),
                    ProductId = reader.GetInt32("productId"),
                    Quantity = reader.GetInt32("quantity")
                });
            }

            return lowStockItems;
        }

        #endregion
    }
}