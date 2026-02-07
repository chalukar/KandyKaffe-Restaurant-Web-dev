using AutoMapper;
using KandyKaffe.MessageBus;
using KandyKaffe.Services.OrderAPI.Data;
using KandyKaffe.Services.OrderAPI.Models;
using KandyKaffe.Services.OrderAPI.Models.Dto;
using KandyKaffe.Services.OrderAPI.Service.IService;
using KandyKaffe.Services.OrderAPI.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;
using System.Linq;

namespace KandyKaffe.Services.OrderAPI.Controllers
{
    [Route("api/order")]
    [ApiController]
    public class OrderAPIController : Controller
    {
        protected ResponseDto _response;
        private IMapper _mapper;
        private readonly AppDbContext _db;
        private IProductService _productService;
        private readonly IMessageBus _messageBus;
        private readonly IConfiguration _configuration;
        public OrderAPIController(AppDbContext db,
            IProductService productService, IMapper mapper, IConfiguration configuration
            , IMessageBus messageBus)
        {
            _db = db;
            _messageBus = messageBus;
            this._response = new ResponseDto();
            _productService = productService;
            _mapper = mapper;
            _configuration = configuration;
        }
        [Authorize]
        [HttpGet("GetOrders")]
        public ResponseDto? Get(string? userId = "")
        {
            try
            {
                IEnumerable<OrderHeader> objectList;
                if ((User.IsInRole(SD.RoleAdmin)) || (User.IsInRole(SD.RoleSuperAdmin)))
                {
                    objectList = _db.OrderHeaders.Include(u => u.OrderDetails).OrderByDescending(u => u.OrderHeaderId).ToList();
                }
                else
                {
                    objectList = _db.OrderHeaders.Include(u => u.OrderDetails)
                        .Where(u => u.UserId == userId).OrderByDescending(u => u.OrderHeaderId).ToList();
                }
                _response.Result = _mapper.Map<IEnumerable<OrderHeaderDto>>(objectList);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [Authorize]
        [HttpGet("GetOrder/{id:int}")]
        public ResponseDto? Get(int id)
        {
            try
            {
                OrderHeader orderHeader = _db.OrderHeaders
                    .Include(u => u.OrderDetails)
                    .Include(u => u.StatusHistory)
                    .First(u => u.OrderHeaderId == id);
                _response.Result = _mapper.Map<OrderHeaderDto>(orderHeader);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }
        [Authorize]
        [HttpPost("CreateOrder")]
        public async Task<ResponseDto> CreateOrder([FromBody] CartDto cartDto)
        {
            try
            {
                OrderHeaderDto orderHeaderDto = _mapper.Map<OrderHeaderDto>(cartDto.CartHeader);
                orderHeaderDto.OrderTime = DateTime.Now;
                orderHeaderDto.CreatedOn = DateTime.Now;
                orderHeaderDto.Status = SD.Status_Pending;
                orderHeaderDto.OrderDetails = _mapper.Map<IEnumerable<OrderDetailsDto>>(cartDto.CartDetails);
                OrderHeader orderCreated = _db.OrderHeaders.Add(_mapper.Map<OrderHeader>(orderHeaderDto)).Entity;
                await _db.SaveChangesAsync();

                // NEW: initial status history
                var history = new OrderStatusHistory
                {
                    OrderHeaderId = orderCreated.OrderHeaderId,
                    OldStatus = SD.Status_Pending,
                    NewStatus = orderCreated.Status,
                    ChangedAt = DateTime.Now,
                    ChangedBy = User.Identity?.Name ?? "System"
                };
                _db.OrderStatusHistories.Add(history);
                await _db.SaveChangesAsync();

                orderHeaderDto.OrderHeaderId = orderCreated.OrderHeaderId;
                _response.Result = orderHeaderDto;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;

        }
        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        [HttpPost("CreateStripeSession")]
        public async Task<ResponseDto> CreateStripeSession([FromBody] StripeRequestDto stripeRequestDto)
        {
            try
            {
                if (stripeRequestDto?.OrderHeader == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Order details were not provided.";
                    return _response;
                }

                var orderHeaderDto = stripeRequestDto.OrderHeader;

                var options = new SessionCreateOptions
                {
                    SuccessUrl = stripeRequestDto.ApprovedUrl,
                    CancelUrl = stripeRequestDto.CancelledUrl,
                    LineItems = new List<SessionLineItemOptions>(),
                    Mode = "payment",

                };

                if (!string.IsNullOrWhiteSpace(orderHeaderDto.CouponCode) && orderHeaderDto.Discount > 0)
                {
                    try
                    {
                        var couponService = new CouponService();
                        _ = couponService.Get(orderHeaderDto.CouponCode);
                        options.Discounts = new List<SessionDiscountOptions>
                        {
                            new SessionDiscountOptions
                            {
                                Coupon = orderHeaderDto.CouponCode
                            }
                        };
                    }
                    catch (StripeException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.NotFound || ex.Message.Contains("No such coupon", StringComparison.OrdinalIgnoreCase))
                    {
                        orderHeaderDto.CouponCode = null;
                        orderHeaderDto.Discount = 0;
                        _response.IsSuccess = false;
                        _response.Message = "Coupon could not be validated with the payment provider and was ignored.";
                    }
                }

                var orderDetails = orderHeaderDto.OrderDetails?
                    .Where(detail => detail != null)
                    .Cast<OrderDetailsDto>()
                    .ToList() ?? new List<OrderDetailsDto>();

                foreach (var item in orderDetails)
                {
                    var sessionLineItem = new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = (long)(item.Price * 100), // Convert to cents
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = item.ProductName ?? "Product",

                            }
                        },
                        Quantity = item.Count
                    };
                    options.LineItems.Add(sessionLineItem);
                }

                var service = new SessionService();
                Session session = await service.CreateAsync(options);
                stripeRequestDto.StripSessionUrl = session.Url;
                OrderHeader? orderHeader = await _db.OrderHeaders.FirstOrDefaultAsync(u => u.OrderHeaderId == orderHeaderDto.OrderHeaderId);
                if (orderHeader == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Order could not be found for payment processing.";
                    return _response;
                }
                orderHeader.StripeSessionId = session.Id;
                await _db.SaveChangesAsync();
                _response.Result = stripeRequestDto;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [Authorize]
        [HttpPost("ValidateStripeSession")]
        public async Task<ResponseDto> ValidateStripeSession([FromBody] int orderheaderId)
        {
            try
            {
                OrderHeader? orderHeader = await _db.OrderHeaders.FirstOrDefaultAsync(u => u.OrderHeaderId == orderheaderId);
                if (orderHeader == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Order not found.";
                    return _response;
                }

                var service = new SessionService();
                Session session = service.Get(orderHeader.StripeSessionId);

                var paymentIntentService = new PaymentIntentService();
                PaymentIntent paymentIntent = paymentIntentService.Get(session.PaymentIntentId);

                if(paymentIntent.Status == "succeeded")
                {
                    //then payment was successful
                    orderHeader.PaymentIntentId = paymentIntent.Id;
                    orderHeader.Status = SD.Status_Approved;
                    await _db.SaveChangesAsync();

                    // NEW: history row for Approved
                    var history = new OrderStatusHistory
                    {
                        OrderHeaderId = orderHeader.OrderHeaderId,
                        OldStatus = null,
                        NewStatus = orderHeader.Status,
                        ChangedAt = DateTime.Now,
                        ChangedBy = User.Identity?.Name ?? "System"
                    };
                    _db.OrderStatusHistories.Add(history);
                    await _db.SaveChangesAsync();

                    RewardsDto rewardsDto = new RewardsDto
                    {
                        OrderId = orderHeader.OrderHeaderId,
                        RewardsActivity = Convert.ToInt32(orderHeader.OrderTotal),
                        UserId = orderHeader.UserId ?? string.Empty
                
                    };

                    string topicName = _configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic") ?? string.Empty;
                    await _messageBus.PublishMessage(rewardsDto, topicName);
                    _response.Result = _mapper.Map<OrderHeaderDto>(orderHeader);
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [Authorize]
        [HttpPost("UpdateOrderStatus/{orderId:int}")]
        public async Task<ResponseDto> UpdateOrderStatus(int orderId, [FromBody] string newStatus)
        {
            try
            {
                if (newStatus is null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Status value is required.";
                    return _response;
                }
                if (string.IsNullOrWhiteSpace(newStatus))
                {
                    _response.IsSuccess = false;
                    _response.Message = "Status value is required.";
                    return _response;
                }
                var statusToApply = newStatus;

                OrderHeader? orderHeader = await _db.OrderHeaders.FirstOrDefaultAsync(u => u.OrderHeaderId == orderId);
                if (orderHeader != null)
                {
                    if (newStatus == SD.Status_Cancelled)
                    {
                        //we will give refund to the user if payment intent exists
                        if (!string.IsNullOrWhiteSpace(orderHeader.PaymentIntentId))
                        {
                            try
                            {
                                var options = new RefundCreateOptions
                                {
                                    Reason = RefundReasons.RequestedByCustomer,
                                    PaymentIntent = orderHeader.PaymentIntentId
                                };
                                var service = new RefundService();
                                Refund refund = service.Create(options);
                                if (refund.Status != "succeeded")
                                {
                                    _response.IsSuccess = false;
                                    _response.Message = "Refund failed. Please try again later.";
                                    return _response;
                                }
                            }
                            catch (StripeException stripeEx)
                            {
                                // If payment intent doesn't exist or is invalid, still allow cancellation
                                // but log the error for admin review
                                if (stripeEx.Message.Contains("No such payment_intent") || 
                                    stripeEx.Message.Contains("No such payment"))
                                {
                                    // Payment intent doesn't exist - order may not have been paid or already refunded
                                    // Still allow cancellation of the order
                                    orderHeader.Status = statusToApply;
                                    await _db.SaveChangesAsync();


                                    _response.IsSuccess = true;
                                    _response.Message = "Order cancelled. Note: Payment intent was not found - refund may have already been processed or payment was not completed.";
                                    return _response;
                                }
                                else
                                {
                                    // Other Stripe errors - rethrow to be caught by outer catch
                                    throw;
                                }
                            }
                        }
                        // Refund successful or no payment intent - update order status
                        orderHeader.Status = statusToApply;
                        await _db.SaveChangesAsync();
                        // NEW: history row for status change
                        var orderHistory = new OrderStatusHistory
                        {
                            OrderHeaderId = orderHeader.OrderHeaderId,
                            OldStatus = orderHeader.Status,
                            NewStatus = statusToApply,
                            ChangedAt = DateTime.Now,
                            ChangedBy = User.Identity?.Name ?? "System"
                        };
                        _db.OrderStatusHistories.Add(orderHistory);
                        await _db.SaveChangesAsync();

                        _response.IsSuccess = true;
                        _response.Message = "Order cancelled successfully.";
                    }
                    else
                    {
                        orderHeader.Status = statusToApply;
                        await _db.SaveChangesAsync();

                        // NEW: history row for status change
                        var orderHistory = new OrderStatusHistory
                        {
                            OrderHeaderId = orderHeader.OrderHeaderId,
                            OldStatus = orderHeader.Status,
                            NewStatus = statusToApply,
                            ChangedAt = DateTime.Now,
                            ChangedBy = User.Identity?.Name ?? "System"
                        };
                        _db.OrderStatusHistories.Add(orderHistory);
                        await _db.SaveChangesAsync();

                        _response.IsSuccess = true;
                        _response.Message = "Order status updated successfully.";
                    }
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "Order not found.";
                    return _response;
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;

        }

        [Authorize]
        [HttpGet("GetOrderStatusHistory/{orderId:int}")]
        public async Task<ResponseDto> GetOrderStatusHistory(int orderId)
        {
            try
            {
                var history = await _db.OrderStatusHistories
                    .Where(h => h.OrderHeaderId == orderId)
                    .OrderByDescending(h => h.ChangedAt)
                    .ToListAsync();

                _response.Result = _mapper.Map<IEnumerable<OrderStatusHistoryDto>>(history);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }



    }
}
