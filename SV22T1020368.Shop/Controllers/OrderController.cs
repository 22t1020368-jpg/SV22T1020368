using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020368.BusinessLayers;
using SV22T1020368.Models.Sales;
using System.Security.Claims;
using SV22T1020368.Shop.AppCodes;

namespace SV22T1020368.Shop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private const string CART_KEY = "Cart";

        #region PRIVATE HELPERS

        /// <summary>
        /// Lấy ID của khách hàng đang đăng nhập từ hệ thống định danh (Claims)
        /// </summary>
        private int GetCustomerId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        /// <summary>
        /// Lấy danh sách các mặt hàng trong giỏ hàng từ Session
        /// </summary>
        private List<CartItem> GetCart() =>
            ApplicationContext.GetSessionData<List<CartItem>>(CART_KEY) ?? new List<CartItem>();

        /// <summary>
        /// Lưu trữ danh sách giỏ hàng vào Session
        /// </summary>
        private void SaveCart(List<CartItem> cart) =>
            ApplicationContext.SetSessionData(CART_KEY, cart);

        /// <summary>
        /// Xóa sạch các mặt hàng trong giỏ hàng (làm trống giỏ)
        /// </summary>
        private void ClearCart() => SaveCart(new List<CartItem>());

        /// <summary>
        /// Kiểm tra xem giỏ hàng có đang trống hay không
        /// </summary>
        private bool IsCartEmpty(List<CartItem> cart) => cart == null || cart.Count == 0;

        /// <summary>
        /// Chuẩn bị các dữ liệu cần thiết (khách hàng, giỏ hàng, tỉnh thành) để hiển thị lên trang thanh toán
        /// </summary>
        private async Task PrepareCheckoutViewData(List<CartItem> cart)
        {
            ViewBag.Customer = await PartnerDataService.GetCustomerAsync(GetCustomerId());
            ViewBag.Cart = cart;
            ViewBag.CartTotal = cart.Sum(x => x.TotalPrice);
            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
        }

        /// <summary>
        /// Xử lý logic tạo đơn hàng mới và lưu chi tiết các mặt hàng vào cơ sở dữ liệu
        /// </summary>
        private async Task<int> CreateOrderAsync(List<CartItem> cart, string province, string address)
        {
            var order = new Order
            {
                CustomerID = GetCustomerId(),
                DeliveryProvince = province,
                DeliveryAddress = address,
                OrderTime = DateTime.Now,
                Status = OrderStatusEnum.New
            };

            int orderId = await SalesDataService.AddOrderAsync(order);

            if (orderId > 0)
            {
                var details = cart.Select(item => new OrderDetail
                {
                    OrderID = orderId,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.Price
                });

                foreach (var d in details)
                    await SalesDataService.AddDetailAsync(d);
            }

            return orderId;
        }

        /// <summary>
        /// Lấy thông tin đơn hàng và kiểm tra quyền sở hữu (đảm bảo khách chỉ xem được đơn của chính mình)
        /// </summary>
        private async Task<Order?> GetValidOrder(int id)
        {
            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null || order.CustomerID != GetCustomerId())
                return null;
            return order;
        }

        #endregion

        // ================= CHECKOUT =================

        /// <summary>
        /// Hiển thị giao diện trang thanh toán đơn hàng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cart = GetCart();
            if (IsCartEmpty(cart))
            {
                TempData["Error"] = "Giỏ hàng trống.";
                return RedirectToAction("Index", "Cart");
            }

            await PrepareCheckoutViewData(cart);
            return View();
        }

        /// <summary>
        /// Tiếp nhận thông tin giao hàng và tiến hành đặt hàng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Checkout(string deliveryProvince, string deliveryAddress)
        {
            var cart = GetCart();
            if (IsCartEmpty(cart))
                return RedirectToAction("Index", "Cart");

            if (string.IsNullOrWhiteSpace(deliveryProvince) || string.IsNullOrWhiteSpace(deliveryAddress))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ thông tin giao hàng.";
                return RedirectToAction("Checkout");
            }

            int orderId = await CreateOrderAsync(cart, deliveryProvince, deliveryAddress);

            if (orderId > 0)
            {
                ClearCart();
                TempData["Success"] = "Đặt hàng thành công!";
                return RedirectToAction("Detail", new { id = orderId });
            }

            TempData["Error"] = "Có lỗi xảy ra.";
            return RedirectToAction("Checkout");
        }

        // ================= HISTORY =================

        /// <summary>
        /// Hiển thị danh sách lịch sử mua hàng của khách hàng (có phân trang và lọc theo trạng thái)
        /// </summary>
        public async Task<IActionResult> History(int status = 0, int page = 1)
        {
            var input = new OrderSearchInput
            {
                Page = page,
                PageSize = 10,
                CustomerId = GetCustomerId(),
                Status = (OrderStatusEnum)status
            };

            var data = await SalesDataService.ListOrdersAsync(input);
            ViewBag.CurrentStatus = status;
            return View(data);
        }

        /// <summary>
        /// Xem chi tiết một đơn hàng cụ thể bao gồm thông tin vận chuyển và danh sách mặt hàng
        /// </summary>
        public async Task<IActionResult> Detail(int id)
        {
            var order = await GetValidOrder(id);
            if (order == null)
                return RedirectToAction("History");

            ViewBag.Details = await SalesDataService.ListDetailsAsync(id);
            return View(order);
        }

        /// <summary>
        /// Xử lý yêu cầu hủy đơn hàng từ phía khách hàng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var order = await GetValidOrder(id);
            if (order == null)
                return RedirectToAction("History");

            bool result = await SalesDataService.CancelOrderAsync(id);
            TempData[result ? "Success" : "Error"] =
                result ? "Đã hủy đơn hàng." : "Không thể hủy đơn hàng.";

            return RedirectToAction("Detail", new { id });
        }
    }
}