using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020368.Admin;
using SV22T1020368.Models.Catalog;
using SV22T1020368.Models.Common;
using SV22T1020368.BusinessLayers;

namespace SV22T1020368.Admin.Controllers
{
    
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager}")]
    public class CategoryController : Controller
    {
        private const int PAGE_SIZE = 10;
        private const string CATEGORY_SEARCH = "CategorySearchInput";

        /// <summary>
        /// Hiển thị giao diện trang danh sách loại hàng và khởi tạo điều kiện tìm kiếm ban đầu
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(CATEGORY_SEARCH);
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
        /// Thực hiện tìm kiếm loại hàng, lưu điều kiện vào Session và trả về danh sách dạng PartialView
        /// </summary>
        public async Task<IActionResult> Search(int page = 1, string searchValue = "")
        {
            var input = new PaginationSearchInput()
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = searchValue ?? ""
            };

            ApplicationContext.SetSessionData(CATEGORY_SEARCH, input);

            var data = await CatalogDataService.ListCategoriesAsync(input);
            return PartialView(data);
        }

        /// <summary>
        /// Hiển thị giao diện để bổ sung một loại hàng mới
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung loại hàng";
            var data = new Category { CategoryID = 0 };
            return View("Edit", data);
        }

        /// <summary>
        /// Xử lý dữ liệu gửi lên để thêm mới một loại hàng vào cơ sở dữ liệu
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create(Category data)
        {
            if (string.IsNullOrWhiteSpace(data.CategoryName))
                ModelState.AddModelError(nameof(Category.CategoryName), "Tên loại hàng là bắt buộc.");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Bổ sung loại hàng";
                return View("Edit", data);
            }

            await CatalogDataService.AddCategoryAsync(data);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Hiển thị giao diện để chỉnh sửa thông tin một loại hàng hiện có
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin loại hàng";
            var data = await CatalogDataService.GetCategoryAsync(id);
            if (data == null)
                return RedirectToAction(nameof(Index));

            return View(data);
        }

        /// <summary>
        /// Xử lý dữ liệu gửi lên để cập nhật thông tin loại hàng vào cơ sở dữ liệu
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Edit(Category data)
        {
            if (string.IsNullOrWhiteSpace(data.CategoryName))
                ModelState.AddModelError(nameof(Category.CategoryName), "Tên loại hàng là bắt buộc.");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Cập nhật thông tin loại hàng";
                return View(data);
            }

            await CatalogDataService.UpdateCategoryAsync(data);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Hiển thị giao diện xác nhận trước khi xóa một loại hàng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await CatalogDataService.GetCategoryAsync(id);
            if (data == null)
                return RedirectToAction(nameof(Index));

            ViewBag.IsUsed = await CatalogDataService.IsUsedCategoryAsync(id);
            return View(data);
        }

        /// <summary>
        /// Xử lý xóa loại hàng khỏi cơ sở dữ liệu
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Delete(int id, string confirm)
        {
            if (!string.IsNullOrEmpty(confirm))
                await CatalogDataService.DeleteCategoryAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}