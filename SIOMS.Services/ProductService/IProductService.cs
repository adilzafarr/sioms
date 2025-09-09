using SIOMS.Models;

namespace SIOMS.Services.Interfaces
{
    public interface IProductService
    {
        Task<ApiResponse<IEnumerable<Product>>> GetAllProductsAsync();
        Task<ApiResponse<Product>> GetProductByIdAsync(int productId);
        Task<ApiResponse<Product>> CreateProductAsync(Product product);
    }
}