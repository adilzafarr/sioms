using SIOMS.Data.Interfaces;
using SIOMS.Models;
using SIOMS.Services.Interfaces;

namespace SIOMS.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
        }

        public async Task<ApiResponse<AddToCartResponse>> AddProductToCart(CartProductDto request)
        {
            try
            {
                // Validate input request
                if (request == null)
                {
                    return new ApiResponse<AddToCartResponse>
                    {
                        Success = false,
                        Message = "Request body is required",
                        Data = new AddToCartResponse { Available = false }
                    };
                }

                // Validate SKU
                if (string.IsNullOrWhiteSpace(request.ProductSKU))
                {
                    return new ApiResponse<AddToCartResponse>
                    {
                        Success = false,
                        Message = "SKU is required and cannot be empty",
                        Data = new AddToCartResponse { Available = false }
                    };
                }

                // Validate quantity
                if (request.Quantity <= 0)
                {
                    return new ApiResponse<AddToCartResponse>
                    {
                        Success = false,
                        Message = "Quantity must be greater than 0",
                        Data = new AddToCartResponse { Available = false }
                    };
                }

                // Check if the product with the desired quantity is available
                var isAvailable = await _customerRepository.IsProductAvailableBySKUAsync(request.ProductSKU, request.Quantity);

                if (isAvailable)
                {
                    return new ApiResponse<AddToCartResponse>
                    {
                        Success = true,
                        Message = "Product is available and can be added to cart",
                        Data = new AddToCartResponse { Available = true }
                    };
                }
                else
                {
                    return new ApiResponse<AddToCartResponse>
                    {
                        Success = true,
                        Message = "Insufficient stock or product not found",
                        Data = new AddToCartResponse { Available = false }
                    };
                }
            }
            catch (Exception)
            {
                // Log exception in real implementation
                return new ApiResponse<AddToCartResponse>
                {
                    Success = false,
                    Message = "An internal server error occurred while checking product availability",
                    Data = new AddToCartResponse { Available = false }
                };
            }
        }

        public async Task<ApiResponse<PlaceOrderResponse>> PlaceOrder(CartDto cart)
        {
            try
            {
                // Validate input cart
                if (cart == null)
                {
                    return new ApiResponse<PlaceOrderResponse>
                    {
                        Success = false,
                        Message = "Cart is required",
                        Data = null
                    };
                }

                // Validate cart items
                if (cart.CartItems == null || !cart.CartItems.Any())
                {
                    return new ApiResponse<PlaceOrderResponse>
                    {
                        Success = false,
                        Message = "Cart cannot be empty",
                        Data = null
                    };
                }

                // Validate each cart item
                foreach (var item in cart.CartItems)
                {
                    if (string.IsNullOrWhiteSpace(item.ProductSKU))
                    {
                        return new ApiResponse<PlaceOrderResponse>
                        {
                            Success = false,
                            Message = "All cart items must have valid SKUs",
                            Data = null
                        };
                    }

                    if (item.Quantity <= 0)
                    {
                        return new ApiResponse<PlaceOrderResponse>
                        {
                            Success = false,
                            Message = "All cart items must have quantities greater than 0",
                            Data = null
                        };
                    }
                }

                // Process the order through the repository
                // This will check availability and reduce stock if successful
                var orderId = await _customerRepository.ProcessOrderAsync(cart);

                if (orderId.HasValue)
                {
                    return new ApiResponse<PlaceOrderResponse>
                    {
                        Success = true,
                        Message = "Order placed successfully",
                        Data = new PlaceOrderResponse { OrderId = orderId.Value.ToString() }
                    };
                }
                else
                {
                    return new ApiResponse<PlaceOrderResponse>
                    {
                        Success = false,
                        Message = "Order could not be placed. Please check product availability.",
                        Data = null
                    };
                }
            }
            catch (Exception)
            {
                // Log exception in real implementation
                return new ApiResponse<PlaceOrderResponse>
                {
                    Success = false,
                    Message = "An internal server error occurred while placing the order",
                    Data = null
                };
            }
        }
    }
}