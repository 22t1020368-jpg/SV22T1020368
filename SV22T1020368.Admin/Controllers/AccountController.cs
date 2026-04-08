using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020368.Admin;
using SV22T1020368.BusinessLayers;
using SV22T1020368.Models.Security;
using System.Security.Claims;

namespace SV22T1020368.Admin.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        /// <summary>
        /// Hiển thị giao diện trang đăng nhập
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Xử lý yêu cầu đăng nhập từ người dùng
        /// </summary>
        /// <param name="email">Địa chỉ email</param>
        /// <param name="password">Mật khẩu</param>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Vui lòng nhập email và mật khẩu.");
                return View();
            }

            // Kiểm tra thông tin tài khoản dưới Database
            var user = await SecurityDataService.AuthorizeAsync(email, password);
            if (user == null)
            {
                ModelState.AddModelError("", "Đăng nhập không thành công. Vui lòng kiểm tra lại email và mật khẩu.");
                return View();
            }

            // Lưu thông tin người dùng vào Session
            ApplicationContext.SetSessionData("UserData", user);

            // Tạo danh sách các Claim (thông tin định danh) của người dùng
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("Photo", user.Photo ?? ""),
            };

            // Phân quyền dựa trên danh sách Roles của người dùng
            if (!string.IsNullOrWhiteSpace(user.RoleNames))
            {
                foreach (var role in user.RoleNames.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    claims.Add(new Claim(ClaimTypes.Role, role.Trim().ToLowerInvariant()));
            }
            else
                claims.Add(new Claim(ClaimTypes.Role, WebUserRoles.Sales));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // Ghi nhận trạng thái đăng nhập vào Cookie
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Đăng xuất khỏi hệ thống và xóa Session/Cookie
        /// </summary>
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        /// <summary>
        /// Hiển thị giao diện đổi mật khẩu
        /// </summary>
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        /// <summary>
        /// Xử lý yêu cầu thay đổi mật khẩu
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(oldPassword))
                ModelState.AddModelError("oldPassword", "Vui lòng nhập mật khẩu cũ.");
            if (string.IsNullOrWhiteSpace(newPassword))
                ModelState.AddModelError("newPassword", "Vui lòng nhập mật khẩu mới.");
            if (newPassword != confirmPassword)
                ModelState.AddModelError("confirmPassword", "Mật khẩu xác nhận không trùng khớp.");

            if (!ModelState.IsValid)
                return View();

            var email = User.FindFirstValue(ClaimTypes.Email) ?? "";

            // Kiểm tra lại mật khẩu cũ trước khi cho đổi
            var checkUser = await SecurityDataService.AuthorizeAsync(email, oldPassword);
            if (checkUser == null)
            {
                ModelState.AddModelError("oldPassword", "Mật khẩu cũ không đúng.");
                return View();
            }

            // Cập nhật mật khẩu mới vào Database
            bool result = await SecurityDataService.ChangePasswordAsync(email, newPassword);
            if (!result)
            {
                ModelState.AddModelError("", "Đổi mật khẩu thất bại. Vui lòng thử lại.");
                return View();
            }

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("ChangePassword");
        }

        /// <summary>
        /// Hiển thị trang thông báo khi người dùng không có quyền truy cập
        /// </summary>
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}