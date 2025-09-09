using SIOMS.Services.Interfaces;
using SIOMS.Data.Interfaces;
using SIOMS.Models;

namespace SIOMS.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        }

        public async Task<ApiResponse<IEnumerable<Product>>> GetAllProductsAsync()
        {
            try
            {
                var products = await _productRepository.GetAllProductsAsync();
                return new ApiResponse<IEnumerable<Product>>
                {
                    Success = true,
                    Message = "Products retrieved successfully",
                    Data = products
                };
            }
            catch (Exception)
            {
                return new ApiResponse<IEnumerable<Product>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving products",
                    Data = new List<Product>()
                };
            }
        }

        public async Task<ApiResponse<Product>> GetProductByIdAsync(int productId)
        {
            try
            {
                if (productId <= 0)
                {
                    return new ApiResponse<Product>
                    {
                        Success = false,
                        Message = "Invalid product ID",
                        Data = null
                    };
                }

                var product = await _productRepository.GetProductByIdAsync(productId);
                if (product == null)
                {
                    return new ApiResponse<Product>
                    {
                        Success = false,
                        Message = "Product not found",
                        Data = null
                    };
                }

                return new ApiResponse<Product>
                {
                    Success = true,
                    Message = "Product retrieved successfully",
                    Data = product
                };
            }
            catch (Exception)
            {
                return new ApiResponse<Product>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the product",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<Product>> CreateProductAsync(Product product)
        {
            try
            {
                // Validate input
                if (product == null)
                {
                    return new ApiResponse<Product>
                    {
                        Success = false,
                        Message = "Product data is required",
                        Data = null
                    };
                }

                if (string.IsNullOrWhiteSpace(product.Name))
                {
                    return new ApiResponse<Product>
                    {
                        Success = false,
                        Message = "Product name is required",
                        Data = null
                    };
                }

                if (string.IsNullOrWhiteSpace(product.Sku))
                {
                    return new ApiResponse<Product>
                    {
                        Success = false,
                        Message = "Product SKU is required",
                        Data = null
                    };
                }

                if (product.Price < 0)
                {
                    return new ApiResponse<Product>
                    {
                        Success = false,
                        Message = "Product price must be non-negative",
                        Data = null
                    };
                }

                if (product.ReorderLevel < 0)
                {
                    return new ApiResponse<Product>
                    {
                        Success = false,
                        Message = "Reorder level must be non-negative",
                        Data = null
                    };
                }

                // Check if SKU already exists
                if (await _productRepository.SkuExistsAsync(product.Sku))
                {
                    return new ApiResponse<Product>
                    {
                        Success = false,
                        Message = "A product with this SKU already exists",
                        Data = null
                    };
                }

                // Create the product
                var createdProduct = await _productRepository.CreateProductAsync(product);
                return new ApiResponse<Product>
                {
                    Success = true,
                    Message = "Product created successfully",
                    Data = createdProduct
                };
            }
            catch (Exception)
            {
                return new ApiResponse<Product>
                {
                    Success = false,
                    Message = "An error occurred while creating the product",
                    Data = null
                };
            }
        }
    }
}