using AutoMapper;
using KandyKaffe.MessageBus;
using KandyKaffe.Services.CartAPI.Data;
using KandyKaffe.Services.CartAPI.Models;
using KandyKaffe.Services.CartAPI.Models.Dto;
using KandyKaffe.Services.CartAPI.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KandyKaffe.Services.CartAPI.Controllers
{
    [Route("api/cart")]
    [ApiController]
    //[Authorize]
    public class CartAPIController : Controller
    {
        private readonly AppDbContext _db;
        private ResponseDto _response;
        private IMapper _mapper;
        private IProductService _productService;
        private ICouponService _couponService;
        private readonly IMessageBus _messageBus;
        private IConfiguration _configuration;
        public CartAPIController(AppDbContext db, IMapper mapper, IProductService productService, ICouponService couponService, IMessageBus messageBus, IConfiguration configuration)
        {
            _db = db;
            _mapper = mapper;
            _response = new ResponseDto();
            _productService = productService;
            _couponService = couponService;
            _messageBus = messageBus;
            _configuration = configuration;
        }
        [HttpGet("GetCart/{userId}")]
        public async Task<ResponseDto> GetCart(string userId)
        {
            try
            {
                CartDto cart = new()
                {
                    CartHeader = _mapper.Map<CartHeaderDto>(_db.CartHeaders.First(u => u.UserId == userId))
                };
                cart.CartDetails = _mapper.Map<IEnumerable<CartDetailsDto>>(_db.CartDetails
                    .Where(u => u.CartHeaderId == cart.CartHeader.CartHeaderId));

                IEnumerable<ProductDto> productDtos = await _productService.GetProducts();

                var detailList = cart.CartDetails?.ToList() ?? new List<CartDetailsDto>();

                foreach (var item in detailList)
                {
                    var product = productDtos.FirstOrDefault(u => u.ProductId == item.ProductId);
                    if (product == null)
                    {
                        item.Product = new ProductDto
                        {
                            ProductId = item.ProductId,
                            Name = "Unknown Product",
                            Description = "Product information not available.",
                            Price = 0,
                            ImageUrl = string.Empty,
                            SubCategory = new SubCategoryDto { SubCategoryName = "Unknown" }
                        };
                        continue;
                    }
                    item.Product = product;
                    cart.CartHeader.CartTotal += (item.Count * product.Price);
                }

                cart.CartDetails = detailList;

                //apply coupon if any
                if (!string.IsNullOrEmpty(cart.CartHeader.CouponCode))
                {
                    CouponDto coupon = await _couponService.GetCoupon(cart.CartHeader.CouponCode);
                    if (coupon != null && cart.CartHeader.CartTotal > coupon.MinAmount)
                    {
                        // Only set the discount amount, don't modify CartTotal
                        cart.CartHeader.Discount = coupon.DiscountAmount;
                    }
                }

                _response.Result = cart;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPost("CartUpsert")]
        public async Task<ResponseDto> CartUpsert(CartDto cartDto)
        {
            try
            {
                var cartHeaderFromDb = await _db.CartHeaders.AsNoTracking()
                    .FirstOrDefaultAsync(u => u.UserId == cartDto.CartHeader.UserId);

                if (cartHeaderFromDb == null)
                {
                    // create header and details
                    CartHeader cartHeader = _mapper.Map<CartHeader>(cartDto.CartHeader);
                    _db.CartHeaders.Add(cartHeader);
                    await _db.SaveChangesAsync();

                    cartDto.CartDetails.First().CartHeaderId = cartHeader.CartHeaderId;
                    _db.CartDetails.Add(_mapper.Map<CartDetails>(cartDto.CartDetails.First()));
                    await _db.SaveChangesAsync();

                }
                else
                {
                    // update header with latest customer info/coupon if provided
                    cartDto.CartHeader.CartHeaderId = cartHeaderFromDb.CartHeaderId;
                    var headerToUpdate = _mapper.Map<CartHeader>(cartDto.CartHeader);
                    // preserve existing coupon if none sent
                    if (string.IsNullOrWhiteSpace(headerToUpdate.CouponCode))
                    {
                        headerToUpdate.CouponCode = cartHeaderFromDb.CouponCode;
                    }
                    _db.CartHeaders.Update(headerToUpdate);
                    await _db.SaveChangesAsync();

                    //if header is not null
                    //check if details has same product
                    var carDetailsFromDb = await _db.CartDetails.AsNoTracking()
                        .FirstOrDefaultAsync(u => u.ProductId == cartDto.CartDetails
                        .First().ProductId && u.CartHeaderId == cartHeaderFromDb.CartHeaderId);

                    if (carDetailsFromDb == null)
                    {
                        //create cartdetails
                        cartDto.CartDetails.First().CartHeaderId = cartHeaderFromDb.CartHeaderId;
                        _db.CartDetails.Add(_mapper.Map<CartDetails>(cartDto.CartDetails.First()));
                        await _db.SaveChangesAsync();

                    }
                    else
                    {
                        //update count in cart details
                        cartDto.CartDetails.First().Count += carDetailsFromDb.Count;
                        cartDto.CartDetails.First().CartHeaderId = carDetailsFromDb.CartHeaderId;
                        cartDto.CartDetails.First().CartDetailsId = carDetailsFromDb.CartDetailsId;
                        _db.CartDetails.Update(_mapper.Map<CartDetails>(cartDto.CartDetails.First()));
                        await _db.SaveChangesAsync();

                    }
                    _response.Result = cartDto;
                }

            }
            catch (Exception ex)
            {
                _response.Message = ex.Message.ToString();
                _response.IsSuccess = false;
            }
            return _response;
        }

        [HttpPost("RemoveCart")]
        public async Task<ResponseDto> RemoveCart([FromBody] int cartDetaisId)
        {
            try
            {
                CartDetails cartDetails = _db.CartDetails
                    .First(u => u.CartDetailsId == cartDetaisId);

                int totalCountofCartItem = _db.CartDetails
                    .Where(u => u.CartHeaderId == cartDetails.CartHeaderId).Count();

                _db.CartDetails.Remove(cartDetails);

                if (totalCountofCartItem == 1)
                {
                    var cartHeaderToRemove = await _db.CartHeaders
                        .FirstOrDefaultAsync(u => u.CartHeaderId == cartDetails.CartHeaderId);

                    _db.CartHeaders.Remove(cartHeaderToRemove);
                }
                await _db.SaveChangesAsync();

                _response.Result = true;

            }
            catch (Exception ex)
            {
                _response.Message = ex.Message.ToString();
                _response.IsSuccess = false;
            }
            return _response;
        }

        [HttpPost("ApplyCoupon")]
        public async Task<object> ApplyCoupon([FromBody] CartDto cartDto)
        {
            try
            {
                var cartFromDb = await _db.CartHeaders.FirstAsync(u => u.UserId == cartDto.CartHeader.UserId);
                cartFromDb.CouponCode = cartDto.CartHeader.CouponCode;
                _db.CartHeaders.Update(cartFromDb);
                await _db.SaveChangesAsync();
                _response.Result = true;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message.ToString();
            }
            return _response;

        }

        [HttpPost("EmailCartRequest")]
        public async Task<object> EmailCartRequest([FromBody] CartDto cartDto)
        {
            try
            {
                await _messageBus.PublishMessage(cartDto, _configuration.GetValue<string>("TopicAndQueueNames:EmailShoppingCartQueue")); 
                _response.Result = true;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.ToString();
            }
            return _response;
        }

        [HttpPost("UpdateQuantity")]
        public async Task<ResponseDto> UpdateQuantity([FromBody] UpdateQuantityDto request)
        {
            try
            {
                if (request == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Invalid request data";
                    return _response;
                }

                var cartDetail = await _db.CartDetails.FirstOrDefaultAsync(u => u.CartDetailsId == request.CartDetailsId);
                
                if (cartDetail == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Cart item not found";
                    return _response;
                }

                cartDetail.Count = request.Count;
                _db.CartDetails.Update(cartDetail);
                await _db.SaveChangesAsync();

                _response.Result = true;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message.ToString();
            }
            return _response;
        }

        //[HttpPost("RemoveCoupon")]
        //public async Task<object> RemoveCoupon([FromBody] CartDto cartDto)
        //{
        //    try
        //    {
        //        var cartFromDb = await _db.CartHeaders.FirstAsync(u => u.UserId == cartDto.CartHeader.UserId);
        //        cartFromDb.CouponCode = "";
        //        _db.CartHeaders.Update(cartFromDb);
        //        await _db.SaveChangesAsync();
        //        _response.Result = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        _response.IsSuccess = false;
        //        _response.Message = ex.ToString();
        //    }
        //    return _response;
        //}


    }
}
