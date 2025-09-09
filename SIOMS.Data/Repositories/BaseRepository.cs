

using SIOMS.Data.Interfaces;
using SIOMS.Models.Interfaces;
using SIOMS.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace SIOMS.Data.Repositories
{
    /// <summary>
    /// Abstract base repository providing common CRUD operations for entities
    /// </summary>
    /// <typeparam name="T">Entity type that implements IEntity</typeparam>
    public abstract class BaseRepository<T> : IBaseRepository<T> where T : class, IEntity
    {
        protected readonly string _connectionString;
        protected readonly IRepositoryConfiguration<T> _repositoryConfiguration;

        protected BaseRepository(IConfiguration configuration, IRepositoryConfiguration<T> repositoryConfiguration)
        {
            _connectionString = configuration.GetConnectionString(DbKeys.ConnectionString)
                ?? throw new ArgumentException("Connection string not found");
            _repositoryConfiguration = repositoryConfiguration ?? throw new ArgumentNullException(nameof(repositoryConfiguration));
        }

        /// <summary>
        /// Retrieves an entity by its ID
        /// </summary>
        /// <param name="id">The entity ID</param>
        /// <returns>The entity if found, null otherwise</returns>
        public virtual async Task<T?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(_repositoryConfiguration.GetByIdStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(_repositoryConfiguration.IdParameterName, SqlDbType.Int).Value = id;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

            if (await reader.ReadAsync())
            {
                var entity = _repositoryConfiguration.MapFromReader(reader);
                entity.Id = id; // Ensure the standardized Id is set
                return entity;
            }

            return null;
        }

        /// <summary>
        /// Retrieves all entities of type T
        /// </summary>
        /// <returns>Collection of all entities</returns>
        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            var entities = new List<T>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(_repositoryConfiguration.GetAllStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var entity = _repositoryConfiguration.MapFromReader(reader);
                entities.Add(entity);
            }

            return entities;
        }

        /// <summary>
        /// Creates a new entity
        /// </summary>
        /// <param name="entity">The entity to create</param>
        /// <returns>The created entity with assigned ID</returns>
        public virtual async Task<T> CreateAsync(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(_repositoryConfiguration.CreateStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            _repositoryConfiguration.AddCreateParameters(command, entity);

            await connection.OpenAsync();
            var insertedId = (int)await command.ExecuteScalarAsync();

            entity.Id = insertedId;
            return entity;
        }

        /// <summary>
        /// Checks if an entity with the specified ID exists
        /// </summary>
        /// <param name="id">The entity ID to check</param>
        /// <returns>True if entity exists, false otherwise</returns>
        public virtual async Task<bool> ExistsAsync(int id)
        {
            if (id <= 0)
                return false;

            var entity = await GetByIdAsync(id);
            return entity != null;
        }

        /// <summary>
        /// Creates a new SQL connection
        /// </summary>
        /// <returns>A new SqlConnection instance</returns>
        protected SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Creates a new SQL command with the specified stored procedure
        /// </summary>
        /// <param name="connection">The SQL connection</param>
        /// <param name="storedProcedure">The stored procedure name</param>
        /// <returns>A new SqlCommand instance</returns>
        protected SqlCommand CreateCommand(SqlConnection connection, string storedProcedure)
        {
            return new SqlCommand(storedProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };
        }
    }
}