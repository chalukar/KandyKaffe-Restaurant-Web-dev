using KandyKaffeWeb_.Models;
using KandyKaffeWeb_.Service;
using KandyKaffeWeb_.Service.IService;
using KandyKaffeWeb_.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;

namespace KandyKaffeWeb_.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly ICouponService _couponService;
        
        public CartController(ICartService cartService, IOrderService orderService, ICouponService couponService)
        {
            _cartService = cartService;
            _orderService = orderService;
            _couponService = couponService;
        }

        [Authorize]
        public async Task<IActionResult> CartIndex()
        {
            return View(await LoadCartDtoBasedOnLoggedInUser());
        }
        [Authorize]
        public async Task<IActionResult> Checkout()
        {
            ViewBag.Cities = GetCities();
            return View(await LoadCartDtoBasedOnLoggedInUser());
        }
        [HttpPost]
        [ActionName("Checkout")]
        public async Task<IActionResult> Checkout(CartDto cartDto)
        {
            // 1. Load cart
            CartDto cart = await LoadCartDtoBasedOnLoggedInUser();

            if (cart == null)
            {
                return RedirectToAction("CartIndex", "Cart");
            }

            // 2. Copy over header data from form
            if (cartDto?.CartHeader != null)
            {
                cart.CartHeader.Phone = cartDto.CartHeader.Phone;
                cart.CartHeader.Email = cartDto.CartHeader.Email;
                cart.CartHeader.FirstName = cartDto.CartHeader.FirstName;
                cart.CartHeader.LastName = cartDto.CartHeader.LastName;
                cart.CartHeader.Address = cartDto.CartHeader.Address;
                cart.CartHeader.City = cartDto.CartHeader.City;
                cart.CartHeader.ZipCode = cartDto.CartHeader.ZipCode;
                cart.CartHeader.Notes = cartDto.CartHeader.Notes;
                cart.CartHeader.ChkDbSave = cartDto.CartHeader.ChkDbSave;
                cart.CartHeader.ChkSameBillingAddress = cartDto.CartHeader.ChkSameBillingAddress;
            }

            // 3. Create order
            ResponseDto? response = await _orderService.CreateOrder(cart);

            if (response == null || !response.IsSuccess || response.Result == null)
            {
                TempData["error"] = response?.Message ?? "Unable to create order. Please try again.";
                return View(cart);
            }

            // 4. Deserialize order header
            var orderHeaderDto = JsonConvert.DeserializeObject<OrderHeaderDto>(
                Convert.ToString(response.Result) ?? string.Empty);

            if (orderHeaderDto == null)
            {
                TempData["error"] = "Order information could not be processed.";
                return View(cart);
            }

            // 5. If order OK, create Stripe session
            if (response.IsSuccess)
            {
                // IMPORTANT: no trailing slash here
                var domain = $"{Request.Scheme}://{Request.Host.Value}";

                var stripeRequestDto = new StripeRequestDto
                {
                    ApprovedUrl = $"{domain}/cart/OrderConfirmation?orderId={orderHeaderDto.OrderHeaderId}",
                    CancelledUrl = $"{domain}/cart/checkout",
                    OrderHeader = orderHeaderDto
                };

                var stripeResponse = await _orderService.CreateStripeSession(stripeRequestDto);
                if (stripeResponse == null || !stripeResponse.IsSuccess || stripeResponse.Result == null)
                {
                    TempData["error"] = stripeResponse?.Message ?? "Unable to initiate payment session.";
                    return View(cart);
                }

                var stripeResponseResult = JsonConvert.DeserializeObject<StripeRequestDto>(
                    Convert.ToString(stripeResponse.Result) ?? string.Empty);

                var sessionUrl = stripeResponseResult?.StripSessionUrl; // or StripeSessionUrl depending on your DTO

                if (string.IsNullOrWhiteSpace(sessionUrl))
                {
                    TempData["error"] = "Payment session URL was not returned.";
                    return View(cart);
                }

                // DEBUG: log or display the URL
                Console.WriteLine("Stripe Session URL: " + sessionUrl);
                // TempData["StripeUrl"] = sessionUrl; // (optional) to show it in the view once

                // Extra safety: validate it looks like a Stripe Checkout URL
                if (!Uri.IsWellFormedUriString(sessionUrl, UriKind.Absolute) ||
                    !sessionUrl.StartsWith("https://checkout.stripe.com/", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["error"] = "Invalid Stripe Checkout URL returned.";
                    return View(cart);
                }

                // 6. Redirect to Stripe Checkout
                return Redirect(sessionUrl);
            }

            TempData["error"] = response.Message ?? "Unable to complete checkout.";
            return View(cart);
        }


        //public async Task<IActionResult> Checkout(CartDto cartDto)
        //{
        //    CartDto cart = await LoadCartDtoBasedOnLoggedInUser();

        //    if (cart == null)
        //    {
        //        return RedirectToAction("CartIndex", "Cart"); // Redirect if cart is null
        //    }
        //    if (cartDto?.CartHeader != null)
        //    {
        //        cart.CartHeader.Phone = cartDto.CartHeader.Phone;
        //        cart.CartHeader.Email = cartDto.CartHeader.Email;
        //        cart.CartHeader.FirstName = cartDto.CartHeader.FirstName;
        //        cart.CartHeader.LastName = cartDto.CartHeader.LastName;
        //    }
        //    ResponseDto? response = await _orderService.CreateOrder(cart);

        //    if (response == null || !response.IsSuccess || response.Result == null)
        //    {
        //        TempData["error"] = response?.Message ?? "Unable to create order. Please try again.";
        //        return View(cart);
        //    }

        //    OrderHeaderDto? orderHeaderDto = JsonConvert.DeserializeObject<OrderHeaderDto>(Convert.ToString(response.Result) ?? string.Empty);

        //    if (orderHeaderDto == null)
        //    {
        //        TempData["error"] = "Order information could not be processed.";
        //        return View(cart);
        //    }

        //    if (response.IsSuccess)
        //    {
        //        //get stripe session and redirect to stripe to place order
        //        var domain = Request.Scheme + "://" + Request.Host.Value + "/";

        //        StripeRequestDto stripeRequestDto = new()
        //        {
        //            ApprovedUrl = domain + "cart/OrderConfirmation?orderId=" + orderHeaderDto.OrderHeaderId,
        //            CancelledUrl = domain + "cart/checkout",
        //            OrderHeader = orderHeaderDto
        //        };

        //        ResponseDto? stripeResponse = await _orderService.CreateStripeSession(stripeRequestDto);
        //        if (stripeResponse == null || !stripeResponse.IsSuccess || stripeResponse.Result == null)
        //        {
        //            TempData["error"] = stripeResponse?.Message ?? "Unable to initiate payment session.";
        //            return View(cart);
        //        }

        //        StripeRequestDto? stripeResponseResult = JsonConvert.DeserializeObject<StripeRequestDto>(Convert.ToString(stripeResponse.Result) ?? string.Empty);
        //        if (stripeResponseResult?.StripSessionUrl == null)
        //        {
        //            TempData["error"] = "Payment session URL was not returned.";
        //            return View(cart);
        //        }

        //        // Proper redirect to Stripe checkout
        //        return Redirect(stripeResponseResult.StripSessionUrl);



        //    }
        //    TempData["error"] = response.Message ?? "Unable to complete checkout.";
        //    return View(cart);
        //}

        public async Task<IActionResult> Remove(int cartDetailsId)
        {
            var userId = User.Claims.Where(u => u.Type == JwtRegisteredClaimNames.Sub)?.FirstOrDefault()?.Value;
            ResponseDto? response = await _cartService.RemoveFromCartAsync(cartDetailsId);
            if (response != null & response.IsSuccess)
            {
                TempData["success"] = "Cart updated successfully";
                return RedirectToAction(nameof(CartIndex));
            }
            return View();
        }

        //[HttpPost]
        //public async Task<IActionResult> ApplyCoupon(CartDto cartDto)
        //{
        //    if (cartDto.CartHeader == null || string.IsNullOrEmpty(cartDto.CartHeader.CouponCode))
        //    {
        //        TempData["error"] = "Coupon Code is required.";
        //        return RedirectToAction(nameof(CartIndex));
        //    }

        //    // Update quantities first if any were changed
        //    if (cartDto.CartDetails != null && cartDto.CartDetails.Any())
        //    {
        //        foreach (var item in cartDto.CartDetails)
        //        {
        //            if (item.Count > 0)
        //            {
        //                // Update quantity via cart service
        //                await _cartService.UpdateCartQuantityAsync(item.CartDetailsId, item.Count);
        //            }
        //        }
        //    }

        //    // Now apply the coupon
        //    ResponseDto? response = await _cartService.ApplyCouponAsync(cartDto);
        //    Console.WriteLine("API Response: " + JsonConvert.SerializeObject(response));

        //    if (response != null & response.IsSuccess)
        //    {
        //        TempData["success"] = "Coupon applied successfully";
        //        var referer = Request.Headers["Referer"].ToString();
        //        if (referer.Contains("/Checkout"))
        //        {
        //            return RedirectToAction(nameof(Checkout));
        //        }
        //        return RedirectToAction(nameof(CartIndex));

        //    }

        //    TempData["error"] = response?.Message ?? "Failed to apply coupon";
        //    return RedirectToAction(nameof(CartIndex));
        //}

        [HttpPost]
        public async Task<IActionResult> ApplyCoupon()
        {
            // Get the coupon code from the form
            var couponCode = Request.Form["CartHeader.CouponCode"].ToString();

            // Trim and convert to uppercase for consistency
            couponCode = couponCode?.Trim().ToUpper();

            if (string.IsNullOrEmpty(couponCode))
            {
                TempData["error"] = "Coupon Code is required.";
                var referer = Request.Headers["Referer"].ToString();
                if (referer.Contains("/Checkout"))
                {
                    return RedirectToAction(nameof(Checkout));
                }
                return RedirectToAction(nameof(CartIndex));
            }

            // Validate coupon exists in database
            ResponseDto? couponResponse = await _couponService.GetCouponAsync(couponCode);
            if (couponResponse == null || !couponResponse.IsSuccess)
            {
                TempData["error"] = couponResponse?.Message ?? $"Coupon code '{couponCode}' is not valid.";
                var referer = Request.Headers["Referer"].ToString();
                if (referer.Contains("/Checkout"))
                {
                    return RedirectToAction(nameof(Checkout));
                }
                return RedirectToAction(nameof(CartIndex));
            }

            // Load the full cart for the current user
            CartDto cartDto = await LoadCartDtoBasedOnLoggedInUser();
            
            if (cartDto == null || cartDto.CartHeader == null)
            {
                TempData["error"] = "Cart not found.";
                return RedirectToAction(nameof(CartIndex));
            }

            // Set the coupon code
            cartDto.CartHeader.CouponCode = couponCode;

            // Apply the coupon via API
            ResponseDto? response = await _cartService.ApplyCouponAsync(cartDto);

            if (response != null & response.IsSuccess)
            {
                TempData["success"] = "Coupon applied successfully";
                var referer2 = Request.Headers["Referer"].ToString();
                if (referer2.Contains("/Checkout"))
                {
                    return RedirectToAction(nameof(Checkout));
                }
                return RedirectToAction(nameof(CartIndex));
            }

            TempData["error"] = response?.Message ?? "Failed to apply coupon";
            var referer3 = Request.Headers["Referer"].ToString();
            if (referer3.Contains("/Checkout"))
            {
                return RedirectToAction(nameof(Checkout));
            }
            return RedirectToAction(nameof(CartIndex));
        }

        [HttpPost]
        public async Task<IActionResult> RemoveCoupon()
        {
            // Load the full cart for the current user
            CartDto cartDto = await LoadCartDtoBasedOnLoggedInUser();
            
            if (cartDto == null || cartDto.CartHeader == null)
            {
                TempData["error"] = "Cart not found.";
                return RedirectToAction(nameof(CartIndex));
            }

            // Clear the coupon code
            cartDto.CartHeader.CouponCode = "";

            // Apply the empty coupon (removes it) via API
            ResponseDto? response = await _cartService.ApplyCouponAsync(cartDto);

            if (response != null && response.IsSuccess)
            {
                TempData["success"] = "Coupon removed successfully";
                var referer = Request.Headers["Referer"].ToString();
                if (referer.Contains("/Checkout"))
                {
                    return RedirectToAction(nameof(Checkout));
                }
                return RedirectToAction(nameof(CartIndex));
            }

            TempData["error"] = response?.Message ?? "Failed to remove coupon";
            var referer2 = Request.Headers["Referer"].ToString();
            if (referer2.Contains("/Checkout"))
            {
                return RedirectToAction(nameof(Checkout));
            }
            return RedirectToAction(nameof(CartIndex));
        }
        private async Task<CartDto> LoadCartDtoBasedOnLoggedInUser()
        {
            var userId = User.Claims.Where(u => u.Type == JwtRegisteredClaimNames.Sub)?.FirstOrDefault()?.Value;
            ResponseDto? response = await _cartService.GetCartByUserIdAsync(userId); 
            if (response != null & response.IsSuccess)
            {
                CartDto cartDto = JsonConvert.DeserializeObject<CartDto>(Convert.ToString(response.Result));
                return cartDto;
            }
            return new CartDto();
        }

        private List<string> GetCities()
        {
            return new List<string>
            {
                "Los Angeles",
                "San Diego",
                "San Jose",
                "San Francisco",
                "Fresno, Sacramento",
                "Long Beach",
                "Oakland",
                "Bakersfield",
                "Anaheim",
                "Stockton",
                
            };
        }
        [HttpPost]
        public async Task<IActionResult> EmailCart(CartDto cartDto)
        {
            CartDto cart = await LoadCartDtoBasedOnLoggedInUser();
            cart.CartHeader.Email = User.Claims.Where(u => u.Type == JwtRegisteredClaimNames.Email)?.FirstOrDefault()?.Value;
            ResponseDto? response = await _cartService.EmailCart(cart);
            if (response != null & response.IsSuccess)
            {
                TempData["success"] = "Email will be processed and sent shortly.";
                return RedirectToAction(nameof(CartIndex));
            }
            return View();
        }

        public async Task<IActionResult> OrderConfirmation(int orderId)
        {
            ResponseDto? response = await _orderService.ValidateStripeSession(orderId);
            if (response != null & response.IsSuccess)
            {
                OrderHeaderDto orderHeaderDto = JsonConvert.DeserializeObject<OrderHeaderDto>(Convert.ToString(response.Result));
                if(orderHeaderDto.Status == SD.Status_Approved)
                {
                    // Clear the cart after successful order
                    try
                    {
                        // Get the current user's cart
                        CartDto cart = await LoadCartDtoBasedOnLoggedInUser();
                        
                        if (cart != null && cart.CartDetails != null && cart.CartDetails.Any())
                        {
                            // Remove all items from the cart
                            foreach (var item in cart.CartDetails)
                            {
                                await _cartService.RemoveFromCartAsync(item.CartDetailsId);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the error but don't prevent showing the confirmation page
                        Console.WriteLine($"Error clearing cart: {ex.Message}");
                    }
                    
                    return View(orderId);
                }
                
            }
            //redirect to cart index if order is not approved
            TempData["error"] = "Order not approved. Please try again.";
            return View(orderId);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAndCheckout(CartDto cartDto)
        {
            try
            {
                // Update quantities first
                if (cartDto.CartDetails != null && cartDto.CartDetails.Any())
                {
                    foreach (var item in cartDto.CartDetails)
                    {
                        if (item.Count > 0)
                        {
                            var response = await _cartService.UpdateCartQuantityAsync(item.CartDetailsId, item.Count);
                            
                            if (response == null || !response.IsSuccess)
                            {
                                TempData["error"] = $"Failed to update cart: {response?.Message}";
                            }
                            else
                            {
                                TempData["success"] = "Successfully updated Cart Details";
                            }
                        }
                    }
                    // Small delay to ensure database updates complete
                    await Task.Delay(200);
                }
                else
                {
                    TempData["error"] = "No cart details to update";
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Failed to update cart quantities";
            }

            // Then redirect to checkout (will reload cart with updated totals)
            return RedirectToAction(nameof(Checkout));
        }
    }
}
