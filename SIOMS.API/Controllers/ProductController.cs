using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SIOMS.Services.Interfaces;
using SIOMS.Models;
using SIOMS.Utilities;

namespace SIOMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IProductService productService, ILogger<ProductController> logger)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets all products
        /// </summary>
        /// <returns>List of all products</returns>
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<IEnumerable<Product>>>> GetAllProducts()
        {
            try
            {
                _logger.LogInformation("Retrieving all products");

                var response = await _productService.GetAllProductsAsync();
                
                if (response.Success)
                {
                    _logger.LogInformation("Successfully retrieved {Count} products", response.Data?.Count() ?? 0);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to retrieve products: {Message}", response.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving all products");
                return StatusCode(500, new ApiResponse<IEnumerable<Product>>
                {
                    Success = false,
                    Message = "An internal server error occurred while retrieving products",
                    Data = new List<Product>()
                });
            }
        }

        /// <summary>
        /// Gets a product by ID
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <returns>Product details</returns>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<Product>>> GetProductById(int id)
        {
            try
            {
                _logger.LogInformation("Retrieving product with ID: {ProductId}", id);

                var response = await _productService.GetProductByIdAsync(id);

                if (response.Success)
                {
                    _logger.LogInformation("Successfully retrieved product with ID: {ProductId}", id);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed to retrieve product with ID: {ProductId}. Reason: {Message}", id, response.Message);
                    if (response.Message.Contains("not found"))
                        return NotFound(response);
                    else
                        return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving product with ID: {ProductId}", id);
                return StatusCode(500, new ApiResponse<Product>
                {
                    Success = false,
                    Message = "An internal server error occurred while retrieving the product",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Creates a new product
        /// </summary>
        /// <param name="product">Product details</param>
        /// <returns>Created product</returns>
        [HttpPost]
        [Authorize (Roles = Roles.Admin + ","+ Roles.Manager)]
        public async Task<ActionResult<ApiResponse<Product>>> CreateProduct([FromBody] Product product)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid product data provided");
                    return BadRequest(new ApiResponse<Product>
                    {
                        Success = false,
                        Message = "Invalid product data provided",
                        Data = null
                    });
                }

                _logger.LogInformation("Creating new product with SKU: {Sku}", product.Sku);

                var response = await _productService.CreateProductAsync(product);

                if (response.Success)
                {
                    _logger.LogInformation("Successfully created product with ID: {ProductId} and SKU: {Sku}",
                        response.Data?.ProductId, response.Data?.Sku);

                    return CreatedAtAction(nameof(GetProductById),
                        new { id = response.Data?.ProductId }, response);
                }
                else
                {
                    _logger.LogWarning("Failed to create product with SKU: {Sku}. Reason: {Message}", product?.Sku, response.Message);
                    if (response.Message.Contains("already exists"))
                        return Conflict(response);
                    else
                        return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating product with SKU: {Sku}", product?.Sku);
                return StatusCode(500, new ApiResponse<Product>
                {
                    Success = false,
                    Message = "An internal server error occurred while creating the product",
                    Data = null
                });
            }
        }
    }
}