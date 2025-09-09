using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SIOMS.Services.Interfaces;
using SIOMS.Models;

namespace SIOMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(ICustomerService customerService, ILogger<CustomerController> logger)
        {
            _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Adds a product to cart and checks if the desired quantity is available
        /// </summary>
        /// <param name="request">Add to cart request containing SKU and quantity</param>
        /// <returns>Response indicating availability and success status</returns>
        [HttpPost("add-to-cart")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<AddToCartResponse>>> AddProductToCart([FromBody] CartProductDto request)
        {
            try
            {
                _logger.LogInformation("Add to cart request received for SKU: {SKU}, Quantity: {Quantity}",
                    request?.ProductSKU, request?.Quantity);

                var response = await _customerService.AddProductToCart(request!);

                if (response.Success)
                {
                    if (response.Data?.Available == true)
                    {
                        _logger.LogInformation("Product {SKU} with quantity {Quantity} is available",
                            request?.ProductSKU, request?.Quantity);
                        return Ok(response);
                    }
                    else
                    {
                        _logger.LogInformation("Product {SKU} with quantity {Quantity} is not available",
                            request?.ProductSKU, request?.Quantity);
                        return Ok(response);
                    }
                }
                else
                {
                    _logger.LogWarning("Add to cart failed for SKU: {SKU}. Reason: {Message}",
                        request?.ProductSKU, response.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing add to cart request for SKU: {SKU}", request?.ProductSKU);
                return StatusCode(500, new ApiResponse<AddToCartResponse>
                {
                    Success = false,
                    Message = "An internal server error occurred while processing the request",
                    Data = new AddToCartResponse { Available = false }
                });
            }
        }

        /// <summary>
        /// Places an order with the provided cart items
        /// </summary>
        /// <param name="cart">Cart containing list of products and quantities to order</param>
        /// <returns>Response indicating order success and details</returns>
        [HttpPost("place-order")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<PlaceOrderResponse>>> PlaceOrder([FromBody] CartDto cart)
        {
            try
            {
                _logger.LogInformation("Place order request received with {ItemCount} items",
                    cart?.CartItems?.Count ?? 0);

                var response = await _customerService.PlaceOrder(cart!);

                if (response.Success)
                {
                    _logger.LogInformation("Order placed successfully. OrderId: {OrderId}", response.Data?.OrderId);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Order placement failed. Reason: {Message}", response.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing place order request");
                return StatusCode(500, new ApiResponse<PlaceOrderResponse>
                {
                    Success = false,
                    Message = "An internal server error occurred while processing the order",
                    Data = null
                });
            }
        }
        
    }
}