using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020368.BusinessLayers;
using SV22T1020368.Models.Common;
using SV22T1020368.Models.Partner;
using System.Security.Claims;

namespace SV22T1020368.Shop.Controllers
{
    public class AccountController : Controller
    {
        // ===== HELPER =====
        private int CurrentUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        private string CurrentEmail() =>
            User.FindFirstValue(ClaimTypes.Email) ?? "";

        private async Task SignInCustomer(Customer c)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, c.CustomerID.ToString()),
                new Claim(ClaimTypes.Name, c.CustomerName),
                new Claim(ClaimTypes.Email, c.Email),
                new Claim("ContactName", c.ContactName ?? "")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity)
            );
        }

        // ================= LOGIN =================
        // THÊM HÀM NÀY ĐỂ HIỆN TRANG ĐĂNG NHẬP (FIX LỖI 405)
        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            // Kiểm tra trống để hiện lỗi dưới ô nhập
            bool hasError = false;
            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError("email", "Vui lòng nhập email.");
                hasError = true;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("password", "Vui lòng nhập mật khẩu.");
                hasError = true;
            }
            if (hasError) return View();

            // 1. Tìm user theo email trước
            var searchResult = await PartnerDataService.ListCustomersAsync(new PaginationSearchInput
            {
                Page = 1,
                PageSize = 1,
                SearchValue = email
            });

            var userByEmail = searchResult.DataItems.FirstOrDefault(x => x.Email == email);

            if (userByEmail == null)
            {
                ViewBag.Error = "Email hoặc mật khẩu không chính xác.";
                return View();
            }

            if (userByEmail.IsLocked)
            {
                ViewBag.Error = "Tài khoản của bạn hiện đang bị khóa.";
                return View();
            }

            // 2. Kiểm tra mật khẩu
            var user = await PartnerDataService.AuthorizeCustomerAsync(email, password);
            if (user == null)
            {
                ViewBag.Error = "Email hoặc mật khẩu không chính xác.";
                return View();
            }

            // 3. Đăng nhập thành công
            await SignInCustomer(user);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // ================= REGISTER =================
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Customer model, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(model.CustomerName))
                ModelState.AddModelError("CustomerName", "Vui lòng nhập tên");

            if (string.IsNullOrWhiteSpace(model.Email))
                ModelState.AddModelError("Email", "Vui lòng nhập email");

            if (string.IsNullOrWhiteSpace(model.Phone))
            {
                ModelState.AddModelError("Phone", "Vui lòng nhập số điện thoại");
            }
            else
            {
                var isNumeric = long.TryParse(model.Phone, out _);
                if (!isNumeric || model.Phone.Length != 10 || !model.Phone.StartsWith("0"))
                {
                    ModelState.AddModelError("Phone", "SĐT phải có 10 số và bắt đầu bằng số 0");
                }
            }

            if (string.IsNullOrWhiteSpace(model.Password) || model.Password.Length < 6)
                ModelState.AddModelError("Password", "Mật khẩu >= 6 ký tự");

            if (model.Password != confirmPassword)
                ModelState.AddModelError("confirmPassword", "Mật khẩu Không khớp");

            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                bool ok = await PartnerDataService.ValidatelCustomerEmailAsync(model.Email, 0);
                if (!ok)
                    ModelState.AddModelError("Email", "Email đã tồn tại");
            }

            if (!ModelState.IsValid)
                return View(model);

            model.IsLocked = false;
            model.ContactName ??= model.CustomerName;

            int id = await PartnerDataService.AddCustomerAsync(model);

            if (id <= 0)
            {
                ViewBag.Error = "Lỗi hệ thống";
                return View(model);
            }

            TempData["Success"] = "Đăng ký thành công!";
            return RedirectToAction("Login");
        }

        // ================= LOGOUT =================
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // ================= PROFILE =================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var customer = await PartnerDataService.GetCustomerAsync(CurrentUserId());
            if (customer == null) return RedirectToAction("Logout");

            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
            return View(customer);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Profile(Customer model)
        {
            var old = await PartnerDataService.GetCustomerAsync(CurrentUserId());
            if (old == null) return RedirectToAction("Logout");

            model.CustomerID = old.CustomerID;
            model.Password = old.Password;
            model.IsLocked = old.IsLocked;

            if (string.IsNullOrWhiteSpace(model.CustomerName))
                ModelState.AddModelError("CustomerName", "Không được để trống");

            if (string.IsNullOrWhiteSpace(model.Email))
                ModelState.AddModelError("Email", "Không được để trống");

            if (string.IsNullOrWhiteSpace(model.Phone))
            {
                ModelState.AddModelError("Phone", "Vui lòng nhập số điện thoại");
            }
            else
            {
                var isNumeric = long.TryParse(model.Phone, out _);
                if (!isNumeric || model.Phone.Length != 10 || !model.Phone.StartsWith("0"))
                {
                    ModelState.AddModelError("Phone", "SĐT phải có 10 số và bắt đầu bằng số 0");
                }
            }

            if (model.Email != old.Email)
            {
                bool ok = await PartnerDataService.ValidatelCustomerEmailAsync(model.Email, model.CustomerID);
                if (!ok)
                    ModelState.AddModelError("Email", "Email đã tồn tại");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View(model);
            }

            await PartnerDataService.UpdateCustomerAsync(model);
            await SignInCustomer(model);

            TempData["Success"] = "Đã cập nhật!";
            return RedirectToAction("Profile");
        }

        // ================= CHANGE PASSWORD =================
        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword() => View();

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            bool hasError = false;
            if (string.IsNullOrWhiteSpace(oldPassword))
            {
                ModelState.AddModelError("oldPassword", "Vui lòng nhập mật khẩu cũ");
                hasError = true;
            }
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                ModelState.AddModelError("newPassword", "Vui lòng nhập mật khẩu mới");
                hasError = true;
            }
            if (newPassword?.Length < 6)
            {
                ModelState.AddModelError("newPassword", "Mật khẩu >= 6 ký tự");
                hasError = true;
            }
            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("confirmPassword", "Mật khẩu xác nhận không khớp");
                hasError = true;
            }

            if (hasError) return View();

            var check = await PartnerDataService.AuthorizeCustomerAsync(CurrentEmail(), oldPassword);
            if (check == null)
            {
                ViewBag.Error = "Sai mật khẩu cũ";
                return View();
            }

            await PartnerDataService.ChangePasswordCustomerAsync(CurrentUserId(), newPassword);

            TempData["Success"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("ChangePassword");
        }

        // ================= ACCESS DENIED =================
        public IActionResult AccessDenied() => View();
    }
}