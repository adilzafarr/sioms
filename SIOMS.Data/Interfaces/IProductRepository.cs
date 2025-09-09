using SIOMS.Models;

namespace SIOMS.Data.Interfaces
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        /// <summary>
        /// Retrieves all products - inherited from IBaseRepository as GetAllAsync
        /// </summary>
        Task<IEnumerable<Product>> GetAllProductsAsync();
        
        /// <summary>
        /// Retrieves a product by ID - inherited from IBaseRepository as GetByIdAsync
        /// </summary>
        Task<Product?> GetProductByIdAsync(int productId);
        
        /// <summary>
        /// Retrieves a product by SKU
        /// </summary>
        Task<Product?> GetProductBySKUAsync(string sku);
        
        /// <summary>
        /// Creates a new product - inherited from IBaseRepository as CreateAsync
        /// </summary>
        Task<Product> CreateProductAsync(Product product);
        
        /// <summary>
        /// Checks if a product with the specified SKU exists
        /// </summary>
        Task<bool> SkuExistsAsync(string sku);
    }
}