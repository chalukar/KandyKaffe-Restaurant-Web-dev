using KandyKaffeWeb_.Models;
using KandyKaffeWeb_.Service.IService;
using KandyKaffeWeb_.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;

namespace KandyKaffeWeb_.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        
        
        [Authorize(Roles = "Admin,SuperAdmin")]
        public IActionResult OrderIndex()
        {
            return View();
        }

        [Authorize]
        public IActionResult MyOrders()
        {
            return View();
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetAll()
        {
            IEnumerable<OrderHeaderDto> list;

            string userId = "";

            // If user is NOT an Admin AND NOT a SuperAdmin, filter by their userId
            if (!User.IsInRole(SD.RoleAdmin) && !User.IsInRole(SD.RoleSuperAdmin))
            {
                userId = User.Claims.Where(u=>u.Type== JwtRegisteredClaimNames.Sub)?.FirstOrDefault()?.Value;
            }

            ResponseDto responseDto = _orderService.GetAllOrder(userId).GetAwaiter().GetResult();

            if (responseDto != null && responseDto.IsSuccess)
            {
                list = JsonConvert.DeserializeObject<List<OrderHeaderDto>>(Convert.ToString(responseDto.Result));
            }
            else
            {
                list = new List<OrderHeaderDto>();
                // Return error information for debugging
                if (responseDto != null && !string.IsNullOrEmpty(responseDto.Message))
                {
                    // Return error in response for frontend to handle
                    return Json(new { 
                        data = list, 
                        error = responseDto.Message,
                        isSuccess = false 
                    });
                }
            }
            return Json(new { data = list });
        }
        [Authorize]
        public async Task<IActionResult> OrderDetails(int orderId)
        {
            OrderHeaderDto orderHeaderDto = new OrderHeaderDto();
            string userId = User.Claims.Where(u => u.Type == JwtRegisteredClaimNames.Sub)?.FirstOrDefault()?.Value;

            var responseDto = await _orderService.GetOrder(orderId);
            if (responseDto != null && responseDto.IsSuccess)
            {
                orderHeaderDto = JsonConvert.DeserializeObject<OrderHeaderDto>(Convert.ToString(responseDto.Result));
            }
            
            // If user is NOT an Admin AND NOT a SuperAdmin AND trying to view another user's order
            if (!User.IsInRole(SD.RoleAdmin) && !User.IsInRole(SD.RoleSuperAdmin) && userId != orderHeaderDto.UserId)
            {
                return NotFound();
            }
            return View(orderHeaderDto);
        }

        [HttpPost("OrderReadyForPickup")]
        public async Task<IActionResult> OrderReadyForPickup(int orderId)
        {
            var responseDto = await _orderService.UpdateOrderStatus(orderId, SD.Status_ReadyForPickup);
            if (responseDto != null && responseDto.IsSuccess)
            {
                TempData["success"] = "Status updated successfully";
                return RedirectToAction(nameof(OrderDetails), new { orderId = orderId });
            }
            TempData["error"] = responseDto?.Message ?? "Failed to update order status";
            return RedirectToAction(nameof(OrderDetails), new { orderId = orderId });
        }

        [HttpPost("CompleteOrder")]
        public async Task<IActionResult> CompleteOrder(int orderId)
        {
            var responseDto = await _orderService.UpdateOrderStatus(orderId, SD.Status_Completed);
            if (responseDto != null && responseDto.IsSuccess)
            {
                TempData["success"] = "Status updated successfully";
                return RedirectToAction(nameof(OrderDetails), new { orderId = orderId });
            }
            TempData["error"] = responseDto?.Message ?? "Failed to update order status";
            return RedirectToAction(nameof(OrderDetails), new { orderId = orderId });
        }

        [HttpPost("CancelOrder")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            var responseDto = await _orderService.UpdateOrderStatus(orderId, SD.Status_Cancelled);
            if (responseDto != null && responseDto.IsSuccess)
            {
                TempData["success"] = "Status updated successfully";
                return RedirectToAction(nameof(OrderDetails), new { orderId = orderId });
            }
            TempData["error"] = responseDto?.Message ?? "Failed to cancel order";
            return RedirectToAction(nameof(OrderDetails), new { orderId = orderId });
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> OrderStatusHistory(int orderId)
        {
            var response = await _orderService.GetOrderStatusHistory(orderId);
            var history = new List<OrderStatusHistoryDto>();

            if (response != null && response.IsSuccess)
            {
                history = JsonConvert.DeserializeObject<List<OrderStatusHistoryDto>>(
                    Convert.ToString(response.Result));
            }

            ViewBag.OrderId = orderId;
            return View(history);
        }
    }
}
