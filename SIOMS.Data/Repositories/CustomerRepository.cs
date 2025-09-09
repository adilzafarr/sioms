using SIOMS.Data.Interfaces;
using SIOMS.Models;
using SIOMS.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace SIOMS.Data.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString(DbKeys.ConnectionString)
                ?? throw new ArgumentException("Connection string not found");
        }

        public async Task<bool> IsProductAvailableBySKUAsync(string sku, int quantity)
        {
            if (string.IsNullOrWhiteSpace(sku) || quantity <= 0)
                return false;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Customer_IsProductAvailableBySKU", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@SKU", SqlDbType.VarChar, 100).Value = sku;
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();

            return result != null && Convert.ToBoolean(result);
        }

        public async Task<bool> AreProductsAvailableAsync(List<CartProductDto> cartItems)
        {
            if (cartItems == null || !cartItems.Any())
                return false;

            // Check each item individually using the single product check
            foreach (var item in cartItems)
            {
                if (!await IsProductAvailableBySKUAsync(item.ProductSKU, item.Quantity))
                    return false;
            }

            return true;
        }

        public async Task<int?> ProcessOrderAsync(CartDto cart)
        {
            if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
                return null;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Customer_ProcessOrder", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Add customer ID parameter
            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = cart.customerId;

            // Create and populate the table-valued parameter
            var cartItemsTable = CreateCartItemsDataTable(cart.CartItems);
            var cartItemsParameter = command.Parameters.AddWithValue("@CartItems", cartItemsTable);
            cartItemsParameter.SqlDbType = SqlDbType.Structured;
            cartItemsParameter.TypeName = "dbo.CartItemType";

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();

            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : null;
        }

        /// <summary>
        /// Converts a list of CartProductDto to a DataTable for use with table-valued parameters
        /// </summary>
        /// <param name="cartItems">List of cart items to convert</param>
        /// <returns>DataTable formatted for CartItemType table-valued parameter</returns>
        private DataTable CreateCartItemsDataTable(List<CartProductDto> cartItems)
        {
            var dataTable = new DataTable();
            dataTable.Columns.Add("ProductSKU", typeof(string));
            dataTable.Columns.Add("Quantity", typeof(int));

            foreach (var item in cartItems)
            {
                dataTable.Rows.Add(item.ProductSKU, item.Quantity);
            }

            return dataTable;
        }

        public async Task<int?> GetProductIdBySKUAsync(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                return null;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Product_GetIdBySKU", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@SKU", SqlDbType.VarChar, 100).Value = sku;

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();

            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : null;
        }
    }
}