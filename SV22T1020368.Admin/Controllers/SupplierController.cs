using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020368.Admin;
using SV22T1020368.Models.Common;
using SV22T1020368.BusinessLayers;
using SV22T1020368.Models.Partner;
using SV22T1020368.Models.DataDictionary;

namespace SV22T1020368.Admin.Controllers
{
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager}")]
    public class SupplierController : Controller
    {
        private const int PAGE_SIZE = 10;
        private const string SUPPLIER_SEARCH = "SupplierSearchInput";

        /// <summary>
        /// Tìm kiếm và hiển thị danh sách nhà cung cấp
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SUPPLIER_SEARCH);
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

        public async Task<IActionResult> Search(int page = 1, string searchValue = "")
        {
            var input = new PaginationSearchInput()
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = searchValue
            };
            ApplicationContext.SetSessionData(SUPPLIER_SEARCH, input);
            var data = await PartnerDataService.ListSuppliersAsync(input);
            return PartialView(data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Title = "Bổ sung nhà cung cấp";
            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
            var data = new Supplier()
            {
                SupplierID = 0
            };
            return View("Edit", data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Supplier data)
        {
            if (string.IsNullOrWhiteSpace(data.SupplierName))
                ModelState.AddModelError(nameof(data.SupplierName), "Tên nhà cung cấp không được để trống");
            if (string.IsNullOrWhiteSpace(data.ContactName))
                ModelState.AddModelError(nameof(data.ContactName), "Tên liên hệ không được để trống");
            if (string.IsNullOrWhiteSpace(data.Email))
                ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
            if (string.IsNullOrWhiteSpace(data.Province))
                ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn tỉnh thành");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Bổ sung nhà cung cấp";
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View("Edit", data);
            }

            int id = await PartnerDataService.AddSupplierAsync(data);
            if (id <= 0)
            {
                ModelState.AddModelError("", "Không thể bổ sung nhà cung cấp. Vui lòng thử lại sau.");
                ViewBag.Title = "Bổ sung nhà cung cấp";
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View("Edit", data);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin nhà cung cấp";
            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
            var data = await PartnerDataService.GetSupplierAsync(id);
            if (data == null)
                return RedirectToAction("Index");

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Supplier data)
        {
            if (string.IsNullOrWhiteSpace(data.SupplierName))
                ModelState.AddModelError(nameof(data.SupplierName), "Tên nhà cung cấp không được để trống");
            if (string.IsNullOrWhiteSpace(data.ContactName))
                ModelState.AddModelError(nameof(data.ContactName), "Tên liên hệ không được để trống");
            if (string.IsNullOrWhiteSpace(data.Email))
                ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
            if (string.IsNullOrWhiteSpace(data.Province))
                ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn tỉnh thành");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Cập nhật thông tin nhà cung cấp";
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View(data);
            }

            bool result = await PartnerDataService.UpdateSupplierAsync(data);
            if (!result)
            {
                ModelState.AddModelError("", "Không thể cập nhật thông tin nhà cung cấp. Vui lòng thử lại sau.");
                ViewBag.Title = "Cập nhật thông tin nhà cung cấp";
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View(data);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            ViewBag.Title = "Xóa nhà cung cấp";
            var data = await PartnerDataService.GetSupplierAsync(id);
            if (data == null)
                return RedirectToAction("Index");

            ViewBag.IsUsed = await PartnerDataService.IsUsedSupplierAsync(id);

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, string confirm)
        {
            bool result = await PartnerDataService.DeleteSupplierAsync(id);
            if (!result)
            {
                TempData["ErrorMessage"] = "Không thể xóa nhà cung cấp này. Có thể là do nhà cung cấp đang có dữ liệu liên quan.";
                return RedirectToAction("Delete", new { id = id });
            }
            return RedirectToAction("Index");
        }
    }
}