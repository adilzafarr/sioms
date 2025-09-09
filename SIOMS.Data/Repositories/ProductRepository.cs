using SIOMS.Data.Interfaces;
using SIOMS.Data.Configuration;
using SIOMS.Models;
using SIOMS.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace SIOMS.Data.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(IConfiguration configuration, IRepositoryConfiguration<Product> repositoryConfiguration)
            : base(configuration, repositoryConfiguration)
        {
        }

        // Implement IBaseRepository methods by delegating to existing methods for backward compatibility
        public new async Task<Product?> GetByIdAsync(int id) => await GetProductByIdAsync(id);
        public new async Task<IEnumerable<Product>> GetAllAsync() => await GetAllProductsAsync();
        public new async Task<Product> CreateAsync(Product entity) => await CreateProductAsync(entity);
        public new async Task<bool> ExistsAsync(int id) => (await GetProductByIdAsync(id)) != null;

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            var products = new List<Product>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Product_GetAll", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                products.Add(new Product
                {
                    ProductId = reader.GetInt32(0),      // productId
                    Name = reader.GetString(1),          // name
                    Sku = reader.GetString(2),           // sku
                    Price = reader.GetDecimal(3),        // price
                    ReorderLevel = reader.GetInt32(4)    // reorderLevel
                });
            }

            return products;
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            if (productId <= 0)
                return null;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Product_GetById", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

            if (await reader.ReadAsync())
            {
                return new Product
                {
                    ProductId = reader.GetInt32(0),      // productId
                    Name = reader.GetString(1),          // name
                    Sku = reader.GetString(2),           // sku
                    Price = reader.GetDecimal(3),        // price
                    ReorderLevel = reader.GetInt32(4)    // reorderLevel
                };
            }

            return null;
        }

        public async Task<Product?> GetProductBySKUAsync(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                return null;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Product_GetBySKU", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@Sku", SqlDbType.VarChar, 100).Value = sku;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

            if (await reader.ReadAsync())
            {
                return new Product
                {
                    ProductId = reader.GetInt32(0),      // productId
                    Name = reader.GetString(1),          // name
                    Sku = reader.GetString(2),           // sku
                    Price = reader.GetDecimal(3),        // price
                    ReorderLevel = reader.GetInt32(4)    // reorderLevel
                };
            }

            return null;
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (string.IsNullOrEmpty(product.Name))
                throw new ArgumentException("Product name cannot be null or empty", nameof(product));

            if (string.IsNullOrEmpty(product.Sku))
                throw new ArgumentException("Product SKU cannot be null or empty", nameof(product));

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Product_Create", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@Name", SqlDbType.VarChar, 255).Value = product.Name;
            command.Parameters.Add("@Sku", SqlDbType.VarChar, 100).Value = product.Sku;
            command.Parameters.Add("@Price", SqlDbType.Decimal).Value = product.Price;
            command.Parameters.Add("@ReorderLevel", SqlDbType.Int).Value = product.ReorderLevel;

            await connection.OpenAsync();
            var insertedId = (int)await command.ExecuteScalarAsync();

            product.ProductId = insertedId;
            return product;
        }

        public async Task<bool> SkuExistsAsync(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                return false;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Product_SkuExists", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@Sku", SqlDbType.VarChar, 100).Value = sku;

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();

            // Handles SQL bit (0/1), DBNull, etc.
            return result != null && Convert.ToBoolean(result);
        }
    }
}