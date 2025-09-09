

using SIOMS.Models.Interfaces;

namespace SIOMS.Data.Interfaces
{
    /// <summary>
    /// Generic base repository interface providing common CRUD operations
    /// </summary>
    /// <typeparam name="T">Entity type that implements IEntity</typeparam>
    public interface IBaseRepository<T> where T : class, IEntity
    {
        /// <summary>
        /// Retrieves an entity by its ID
        /// </summary>
        /// <param name="id">The entity ID</param>
        /// <returns>The entity if found, null otherwise</returns>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Retrieves all entities of type T
        /// </summary>
        /// <returns>Collection of all entities</returns>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Creates a new entity
        /// </summary>
        /// <param name="entity">The entity to create</param>
        /// <returns>The created entity with assigned ID</returns>
        Task<T> CreateAsync(T entity);

        /// <summary>
        /// Checks if an entity with the specified ID exists
        /// </summary>
        /// <param name="id">The entity ID to check</param>
        /// <returns>True if entity exists, false otherwise</returns>
        Task<bool> ExistsAsync(int id);
    }
}