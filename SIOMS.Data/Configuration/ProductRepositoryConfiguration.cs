using SIOMS.Data.Interfaces;
using SIOMS.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using SIOMS.Utilities;

namespace SIOMS.Data.Configuration
{
    /// <summary>
    /// Repository configuration for Product entity
    /// </summary>
    public class ProductRepositoryConfiguration : IRepositoryConfiguration<Product>
    {
        public string GetByIdStoredProcedure => DbKeys.StoredProcedures.Product.GetById;
        public string GetAllStoredProcedure => DbKeys.StoredProcedures.Product.GetAll;
        public string CreateStoredProcedure => DbKeys.StoredProcedures.Product.Create;
        public string IdParameterName => "@ProductId";

        public Product MapFromReader(SqlDataReader reader)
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

        public void AddCreateParameters(SqlCommand command, Product entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (string.IsNullOrEmpty(entity.Name))
                throw new ArgumentException("Product name cannot be null or empty", nameof(entity));

            if (string.IsNullOrEmpty(entity.Sku))
                throw new ArgumentException("Product SKU cannot be null or empty", nameof(entity));

            command.Parameters.Add("@Name", SqlDbType.VarChar, 255).Value = entity.Name;
            command.Parameters.Add("@Sku", SqlDbType.VarChar, 100).Value = entity.Sku;
            command.Parameters.Add("@Price", SqlDbType.Decimal).Value = entity.Price;
            command.Parameters.Add("@ReorderLevel", SqlDbType.Int).Value = entity.ReorderLevel;
        }
    }
}