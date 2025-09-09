using Microsoft.Data.SqlClient;

namespace SIOMS.Data.Interfaces
{
    /// <summary>
    /// Configuration interface for repository stored procedures and parameters
    /// </summary>
    /// <typeparam name="T">The entity type</typeparam>
    public interface IRepositoryConfiguration<T>
    {
        /// <summary>
        /// Stored procedure name for GetById operation
        /// </summary>
        string GetByIdStoredProcedure { get; }

        /// <summary>
        /// Stored procedure name for GetAll operation
        /// </summary>
        string GetAllStoredProcedure { get; }

        /// <summary>
        /// Stored procedure name for Create operation
        /// </summary>
        string CreateStoredProcedure { get; }

        /// <summary>
        /// Parameter name for the entity ID (e.g., "@UserId", "@ProductId")
        /// </summary>
        string IdParameterName { get; }

        /// <summary>
        /// Maps entity data from SqlDataReader to entity object
        /// </summary>
        /// <param name="reader">The SqlDataReader containing entity data</param>
        /// <returns>Mapped entity object</returns>
        T MapFromReader(SqlDataReader reader);

        /// <summary>
        /// Adds parameters for Create operation to SqlCommand
        /// </summary>
        /// <param name="command">The SqlCommand to add parameters to</param>
        /// <param name="entity">The entity to create</param>
        void AddCreateParameters(SqlCommand command, T entity);
    }
}