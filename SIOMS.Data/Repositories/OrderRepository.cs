using SIOMS.Data.Interfaces;
using SIOMS.Models;
using SIOMS.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace SIOMS.Data.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString(DbKeys.ConnectionString)
                ?? throw new ArgumentException("Connection string not found");
        }

        public async Task<IEnumerable<OrderWithItemsDto>> GetPendingOrdersAsync(int warehouseId)
        {
            var orders = new List<OrderWithItemsDto>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Orders_GetPending", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                // Filter by warehouseId if the FulfilledBy matches the warehouseId
                var fulfilledBy = reader.GetInt32("fulfilledBy");
                if (fulfilledBy == warehouseId)
                {
                    orders.Add(new OrderWithItemsDto
                    {
                        OrderId = reader.GetInt32("orderId"),
                        CustomerId = reader.GetInt32("customerId"),
                        OrderDate = reader.GetDateTime("orderDate"),
                        Status = reader.GetString("status"),
                        ProductId = reader.GetInt32("productId"),
                        Quantity = reader.GetInt32("quantity"),
                        FulfilledBy = fulfilledBy
                    });
                }
            }

            return orders;
        }

        public async Task<IEnumerable<OrderWithItemsDto>> GetAllOrdersAsync(int warehouseId)
        {
            var orders = new List<OrderWithItemsDto>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Orders_GetAll", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@warehouseId", warehouseId);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                orders.Add(new OrderWithItemsDto
                {
                    OrderId = reader.GetInt32("orderId"),
                    CustomerId = reader.GetInt32("customerId"),
                    OrderDate = reader.GetDateTime("orderDate"),
                    Status = reader.GetString("status"),
                    ProductId = reader.GetInt32("productId"),
                    Quantity = reader.GetInt32("quantity"),
                    FulfilledBy = reader.GetInt32("fulfilledBy")
                });
            }

            return orders;
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, int statusId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "UPDATE dbo.Orders SET statusId = @statusId WHERE orderId = @orderId",
                connection);

            command.Parameters.AddWithValue("@orderId", orderId);
            command.Parameters.AddWithValue("@statusId", statusId);

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<IEnumerable<OrderWithItemsDto>> GetOrderItemsAsync(int orderId)
        {
            var orderItems = new List<OrderWithItemsDto>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(@"
                SELECT
                    o.orderId,
                    o.customerId,
                    o.orderDate,
                    s.statusName as status,
                    oi.productId,
                    oi.quantity,
                    oi.fulfilledBy
                FROM dbo.Orders o
                INNER JOIN dbo.OrderItems oi ON o.orderId = oi.orderId
                INNER JOIN dbo.OrderStatus s ON o.statusId = s.statusId
                WHERE o.orderId = @orderId", connection);

            command.Parameters.AddWithValue("@orderId", orderId);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                orderItems.Add(new OrderWithItemsDto
                {
                    OrderId = reader.GetInt32("orderId"),
                    CustomerId = reader.GetInt32("customerId"),
                    OrderDate = reader.GetDateTime("orderDate"),
                    Status = reader.GetString("status"),
                    ProductId = reader.GetInt32("productId"),
                    Quantity = reader.GetInt32("quantity"),
                    FulfilledBy = reader.GetInt32("fulfilledBy")
                });
            }

            return orderItems;
        }

        public async Task<(bool Success, string Message)> RejectOrderWithInventoryRestoreAsync(int orderId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Orders_RejectWithInventoryRestore", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Input parameter
            command.Parameters.AddWithValue("@orderId", orderId);

            // Output parameters
            var resultCodeParam = new SqlParameter("@resultCode", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            var resultMessageParam = new SqlParameter("@resultMessage", SqlDbType.NVarChar, 500)
            {
                Direction = ParameterDirection.Output
            };

            command.Parameters.Add(resultCodeParam);
            command.Parameters.Add(resultMessageParam);

            try
            {
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                var resultCode = (int)resultCodeParam.Value;
                var resultMessage = resultMessageParam.Value?.ToString() ?? "Unknown error";

                return resultCode switch
                {
                    0 => (true, "Order rejected successfully and inventory restored"),
                    1 => (false, "Order not found"),
                    2 => (false, "Order is already rejected"),
                    3 => (false, "Cannot reject a shipped order"),
                    _ => (false, resultMessage)
                };
            }
            catch (Exception ex)
            {
                return (false, $"Database error occurred: {ex.Message}");
            }
        }
    }
}