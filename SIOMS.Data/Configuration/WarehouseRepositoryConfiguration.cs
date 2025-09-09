using SIOMS.Data.Interfaces;
using SIOMS.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using SIOMS.Utilities;

namespace SIOMS.Data.Configuration
{
    /// <summary>
    /// Repository configuration for Warehouse entity
    /// </summary>
    public class WarehouseRepositoryConfiguration : IRepositoryConfiguration<Warehouse>
    {
        public string GetByIdStoredProcedure => DbKeys.StoredProcedures.Warehouse.GetById;
        public string GetAllStoredProcedure => DbKeys.StoredProcedures.Warehouse.GetAll;
        public string CreateStoredProcedure => DbKeys.StoredProcedures.Warehouse.Create;
        public string IdParameterName => DbKeys.StoredProcedures.Parameters.WarehouseId;

        public Warehouse MapFromReader(SqlDataReader reader)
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

        public void AddCreateParameters(SqlCommand command, Warehouse entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (string.IsNullOrEmpty(entity.Name))
                throw new ArgumentException("Warehouse name cannot be null or empty", nameof(entity));

            if (string.IsNullOrEmpty(entity.Street))
                throw new ArgumentException("Street cannot be null or empty", nameof(entity));

            if (string.IsNullOrEmpty(entity.City))
                throw new ArgumentException("City cannot be null or empty", nameof(entity));

            if (string.IsNullOrEmpty(entity.State))
                throw new ArgumentException("State cannot be null or empty", nameof(entity));

            if (string.IsNullOrEmpty(entity.Country))
                throw new ArgumentException("Country cannot be null or empty", nameof(entity));

            command.Parameters.Add("@Name", SqlDbType.VarChar, 255).Value = entity.Name;
            command.Parameters.Add("@Street", SqlDbType.VarChar, 100).Value = entity.Street;
            command.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = entity.City;
            command.Parameters.Add("@State", SqlDbType.VarChar, 50).Value = entity.State;
            command.Parameters.Add("@Country", SqlDbType.VarChar, 3).Value = entity.Country;
        }
    }
}