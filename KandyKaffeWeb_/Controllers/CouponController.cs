using KandyKaffeWeb_.Models;
using KandyKaffeWeb_.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace KandyKaffeWeb_.Controllers
{
    public class CouponController : Controller
    {
        private readonly ICouponService _couponService;
        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!(User?.Identity?.IsAuthenticated ?? false))
            {
                TempData["error"] = "Please log in to manage coupons.";
                var returnUrl = Request.Path + Request.QueryString;
                context.Result = RedirectToAction("Login", "Auth", new { returnUrl });
                return;
            }

            base.OnActionExecuting(context);
        }
        public async Task<IActionResult> CouponIndex()
        {
            List<CouponDto>? list = new();
            ResponseDto responseDto = await _couponService.GetAllCouponAsync();
            if (responseDto != null && responseDto.IsSuccess)
            {
                list = JsonConvert.DeserializeObject<List<CouponDto>>(Convert.ToString(responseDto.Result));
            }
            else
            {
                TempData["error"] = responseDto?.Message;
            }
            return View(list);
        }

        public async Task<IActionResult> CouponCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CouponCreate(CouponDto model)
        {
            // Trim and convert coupon code to uppercase before validation
            if (!string.IsNullOrEmpty(model.CouponCode))
            {
                model.CouponCode = model.CouponCode.Trim().ToUpper();
            }

            if (ModelState.IsValid)
            {
                ResponseDto responseDto = await _couponService.CreateCouponAsync(model);
                if (responseDto != null && responseDto.IsSuccess)
                {
                    TempData["success"] = "Coupon created successfully";
                    return RedirectToAction(nameof(CouponIndex));
                }
                else
                {
                    TempData["error"] = responseDto?.Message;
                }
            }
            return View(model);
        }


        public async Task<IActionResult> CouponDelete(int couponId)
        {
            ResponseDto responseDto = await _couponService.GetCouponByIdAsync(couponId);
            if (responseDto != null && responseDto.IsSuccess)
            {
                CouponDto? model = JsonConvert.DeserializeObject<CouponDto>(Convert.ToString(responseDto.Result));
                return View(model);
            }
            else
            {
                TempData["error"] = responseDto?.Message;
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> CouponDelete(CouponDto couponDto)
        {
            ResponseDto responseDto = await _couponService.DeleteCouponAsync(couponDto.CouponId);
            if (responseDto != null && responseDto.IsSuccess)
            {
                TempData["success"] = "Coupon deleted successfully";
                return RedirectToAction(nameof(CouponIndex));
            }
            else
            {
                TempData["error"] = responseDto?.Message;
            }
            return View(couponDto);
        }

        // GET: /Coupon/UpdateCoupon
        public async Task<IActionResult> CouponUpdate(int couponId)
        {
            var responseDto = await _couponService.GetCouponByIdAsync(couponId);

            if (responseDto != null && responseDto.IsSuccess && responseDto.Result != null)
            {
                var model = JsonConvert.DeserializeObject<CouponDto>(Convert.ToString(responseDto.Result)!);
                return View(model);
            }

            TempData["error"] = responseDto?.Message ?? "Unable to load coupon.";
            return RedirectToAction(nameof(CouponIndex));
        }

        // POST: /Coupon/UpdateCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CouponUpdate(CouponDto couponDto)
        {
            // Trim and convert coupon code to uppercase before validation
            if (!string.IsNullOrEmpty(couponDto.CouponCode))
            {
                couponDto.CouponCode = couponDto.CouponCode.Trim().ToUpper();
            }

            if (!ModelState.IsValid)
            {
                TempData["error"] = "Please fix the validation errors.";
                return View(couponDto);
            }

            var responseDto = await _couponService.UpdateCouponAsync(couponDto);

            if (responseDto != null && responseDto.IsSuccess)
            {
                TempData["success"] = "Coupon updated successfully";
                return RedirectToAction(nameof(CouponIndex));
            }

            TempData["error"] = responseDto?.Message ?? "Error updating coupon.";
            return View(couponDto);
        }
    }
}
