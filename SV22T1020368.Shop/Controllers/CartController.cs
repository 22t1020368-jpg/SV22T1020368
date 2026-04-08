using Microsoft.AspNetCore.Mvc;
using SV22T1020368.BusinessLayers;
using SV22T1020368.Shop.AppCodes;

namespace SV22T1020368.Shop.Controllers
{
    public class CartController : Controller
    {
        private const string CART_KEY = "Cart";

        #region PRIVATE HELPERS

        /// <summary>
        /// Lấy giỏ hàng từ Session
        /// </summary>
        private List<CartItem> GetCart() =>
            ApplicationContext.GetSessionData<List<CartItem>>(CART_KEY) ?? new List<CartItem>();

        /// <summary>
        /// Lưu giỏ hàng vào Session
        /// </summary>
        private void SaveCart(List<CartItem> cart) =>
            ApplicationContext.SetSessionData(CART_KEY, cart);

        /// <summary>
        /// Lấy URL quay lại
        /// </summary>
        private string GetReturnUrl(string returnUrl) =>
            string.IsNullOrWhiteSpace(returnUrl)
                ? Url.Action("Index", "Product")!
                : returnUrl;

        /// <summary>
        /// Kiểm tra đăng nhập
        /// </summary>
        private bool IsNotLoggedIn() =>
            !User.Identity?.IsAuthenticated ?? true;

        #endregion


        /// <summary>
        /// Hiển thị giỏ hàng
        /// </summary>
        public IActionResult Index()
        {
            return View(GetCart());
        }

        

        /// <summary>
        /// Thêm sản phẩm vào giỏ hàng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1, string returnUrl = "")
        {
            string url = GetReturnUrl(returnUrl);

            // Check login
            if (IsNotLoggedIn())
                return RedirectToAction("Login", "Account", new { returnUrl = url });

            var cart = GetCart();

            // Tìm sản phẩm trong giỏ
            var item = cart.FirstOrDefault(c => c.ProductID == productId);

            if (item != null)
            {
                item.Quantity += Math.Max(1, quantity);
            }
            else
            {
                var product = await CatalogDataService.GetProductAsync(productId);
                if (product == null) return Redirect(url);

                cart.Add(new CartItem
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    Photo = product.Photo ?? "no-image.png",
                    Unit = product.Unit,
                    Price = product.Price,
                    Quantity = Math.Max(1, quantity)
                });
            }

            SaveCart(cart);

            // Ajax
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new
                {
                    success = true,
                    message = "Thêm thành công!",
                    count = cart.Sum(c => c.Quantity)
                });
            }

            return Redirect(url);
        }

        

        /// <summary>
        /// Cập nhật số lượng sản phẩm
        /// </summary>
        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductID == productId);

            if (item != null)
            {
                if (quantity <= 0)
                    cart.Remove(item);
                else
                    item.Quantity = quantity;

                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

       

        /// <summary>
        /// Xóa 1 sản phẩm khỏi giỏ
        /// </summary>
        [HttpPost]
        public IActionResult RemoveItem(int productId)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.ProductID == productId);

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Xóa toàn bộ giỏ hàng
        /// </summary>
        [HttpPost]
        public IActionResult Clear()
        {
            SaveCart(new List<CartItem>());
            return RedirectToAction("Index");
        }
    }
}