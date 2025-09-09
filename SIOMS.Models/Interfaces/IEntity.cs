namespace SIOMS.Models.Interfaces
{
    /// <summary>
    /// Base interface for all entities that can be managed by the generic repository
    /// </summary>
    public interface IEntity
    {
        /// <summary>
        /// Standardized identifier property for all entities
        /// </summary>
        int Id { get; set; }
    }
}