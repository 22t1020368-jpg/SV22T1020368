using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020368.Admin;
using SV22T1020368.BusinessLayers;
using SV22T1020368.Models.Partner;
using SV22T1020368.Models.Common;

namespace SV22T1020368.Admin.Controllers
{
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager},{WebUserRoles.Sales}")]
    public class CustomerController : Controller
    {
        private const int PAGE_SIZE = 10;
        private const string CUSTOMER_SEARCH = "CustomerSearchInput";

        /// <summary>
        /// Hiển thị giao diện trang danh sách khách hàng và lấy lại điều kiện tìm kiếm từ Session
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(CUSTOMER_SEARCH);
            if (input == null)
            {
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = PAGE_SIZE,
                    SearchValue = ""
                };
            }
            return View(input);
        }

        /// <summary>
        /// Thực hiện tìm kiếm khách hàng bằng Ajax và lưu điều kiện tìm kiếm vào Session
        /// </summary>
        public async Task<IActionResult> Search(int page = 1, string searchValue = "")
        {
            var input = new PaginationSearchInput()
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = searchValue ?? ""
            };

            ApplicationContext.SetSessionData(CUSTOMER_SEARCH, input);

            var data = await PartnerDataService.ListCustomersAsync(input);
            return PartialView(data);
        }

        /// <summary>
        /// Hiển thị giao diện để bổ sung một khách hàng mới
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Title = "Bổ sung khách hàng";
            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
            return View(new Customer
            {
                CustomerID = 0,
                IsLocked = false
            });
        }

        /// <summary>
        /// Xử lý dữ liệu gửi lên để thêm mới một khách hàng vào hệ thống
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create(Customer data)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(data.CustomerName))
                ModelState.AddModelError(nameof(data.CustomerName), "Tên khách hàng không được để trống");
            if (string.IsNullOrWhiteSpace(data.ContactName))
                ModelState.AddModelError(nameof(data.ContactName), "Tên liên hệ không được để trống");
            if (string.IsNullOrWhiteSpace(data.Email))
                ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
            if (string.IsNullOrWhiteSpace(data.Province))
                ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn tỉnh thành");

            // Kiểm tra Email trùng
            if (!string.IsNullOrWhiteSpace(data.Email) &&
                !await PartnerDataService.ValidatelCustomerEmailAsync(data.Email, data.CustomerID))
                ModelState.AddModelError(nameof(data.Email), "Email này đã được sử dụng bởi khách hàng khác");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Bổ sung khách hàng";
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View(data);
            }

            int id = await PartnerDataService.AddCustomerAsync(data);
            if (id <= 0)
            {
                ModelState.AddModelError("", "Không thể bổ sung khách hàng.");
                ViewBag.Title = "Bổ sung khách hàng";
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View(data);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Hiển thị giao diện để chỉnh sửa thông tin khách hàng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin khách hàng";
            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();

            var data = await PartnerDataService.GetCustomerAsync(id);
            return data == null ? RedirectToAction("Index") : View(data);
        }

        /// <summary>
        /// Xử lý cập nhật thông tin khách hàng vào cơ sở dữ liệu
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Edit(Customer data)
        {
            if (string.IsNullOrWhiteSpace(data.CustomerName))
                ModelState.AddModelError(nameof(data.CustomerName), "Tên khách hàng không được để trống");
            if (string.IsNullOrWhiteSpace(data.ContactName))
                ModelState.AddModelError(nameof(data.ContactName), "Tên liên hệ không được để trống");
            if (string.IsNullOrWhiteSpace(data.Email))
                ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
            if (string.IsNullOrWhiteSpace(data.Province))
                ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn tỉnh thành");

            if (!string.IsNullOrWhiteSpace(data.Email) &&
                !await PartnerDataService.ValidatelCustomerEmailAsync(data.Email, data.CustomerID))
                ModelState.AddModelError(nameof(data.Email), "Email này đã được sử dụng bởi khách hàng khác");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Cập nhật thông tin khách hàng";
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View(data);
            }

            bool result = await PartnerDataService.UpdateCustomerAsync(data);
            if (!result)
            {
                ModelState.AddModelError("", "Không thể cập nhật khách hàng.");
                ViewBag.Title = "Cập nhật thông tin khách hàng";
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View(data);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Hiển thị giao diện xác nhận xóa khách hàng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            ViewBag.Title = "Xóa khách hàng";
            var data = await PartnerDataService.GetCustomerAsync(id);
            return data == null ? RedirectToAction("Index") : View(data);
        }

        /// <summary>
        /// Thực hiện xóa khách hàng khỏi cơ sở dữ liệu
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Delete(int id, string confirm)
        {
            bool result = await PartnerDataService.DeleteCustomerAsync(id);
            if (!result)
            {
                TempData["ErrorMessage"] = "Không thể xóa khách hàng này (có thể do khách hàng đã có dữ liệu đơn hàng).";
                return RedirectToAction("Delete", new { id });
            }
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Hiển thị giao diện đổi mật khẩu cho tài khoản khách hàng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ChangePassword(int id)
        {
            ViewBag.Title = "Đổi mật khẩu khách hàng";
            var data = await PartnerDataService.GetCustomerAsync(id);
            return data == null ? RedirectToAction("Index") : View(data);
        }

        /// <summary>
        /// Xử lý cập nhật mật khẩu mới cho khách hàng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ChangePassword(int id, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
                ModelState.AddModelError("newPassword", "Vui lòng nhập mật khẩu mới");
            if (newPassword != confirmPassword)
                ModelState.AddModelError("confirmPassword", "Mật khẩu xác nhận không trùng khớp");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Đổi mật khẩu khách hàng";
                var data = await PartnerDataService.GetCustomerAsync(id);
                return View(data);
            }

            bool result = await PartnerDataService.ChangePasswordCustomerAsync(id, newPassword);
            if (!result)
            {
                ModelState.AddModelError("", "Hệ thống đang bận, không thể đổi mật khẩu lúc này.");
                ViewBag.Title = "Đổi mật khẩu khách hàng";
                var data = await PartnerDataService.GetCustomerAsync(id);
                return View(data);
            }

            return RedirectToAction("Index");
        }
    }
}