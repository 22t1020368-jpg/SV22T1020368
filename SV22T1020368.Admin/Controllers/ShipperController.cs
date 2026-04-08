using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020368.Admin;
using SV22T1020368.Models.Common;
using SV22T1020368.Models.Partner;
using SV22T1020368.BusinessLayers;

namespace SV22T1020368.Admin.Controllers
{
    [Authorize(Roles = WebUserRoles.Administrator)]
    public class ShipperController : Controller
    {
        private const int PAGE_SIZE = 10;
        private const string SHIPPER_SEARCH = "ShipperSearchInput";

        /// <summary>
        /// Giao diện tìm kiếm và hiển thị danh sách người giao hàng
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SHIPPER_SEARCH);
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
            ApplicationContext.SetSessionData(SHIPPER_SEARCH, input);
            var data = await PartnerDataService.ListShippersAsync(input);
            return PartialView(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var data = new Shipper { ShipperID = 0 };
            return View("Edit", data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Shipper data)
        {
            if (string.IsNullOrWhiteSpace(data.ShipperName))
                ModelState.AddModelError(nameof(data.ShipperName), "Tên người giao hàng không được để trống");

            if (!ModelState.IsValid)
                return View("Edit", data);

            await PartnerDataService.AddShipperAsync(data);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var data = await PartnerDataService.GetShipperAsync(id);
            if (data == null)
                return RedirectToAction(nameof(Index));

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Shipper data)
        {
            if (string.IsNullOrWhiteSpace(data.ShipperName))
                ModelState.AddModelError(nameof(data.ShipperName), "Tên người giao hàng không được để trống");

            if (!ModelState.IsValid)
                return View("Edit", data);

            await PartnerDataService.UpdateShipperAsync(data);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await PartnerDataService.GetShipperAsync(id);
            if (data == null)
                return RedirectToAction(nameof(Index));

            ViewBag.IsUsed = await PartnerDataService.IsUsedShipperAsync(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, string confirm)
        {
            if (string.IsNullOrWhiteSpace(confirm))
                return RedirectToAction(nameof(Index));

            var ok = await PartnerDataService.DeleteShipperAsync(id);
            if (!ok)
            {
                TempData["ErrorMessage"] = "Không thể xóa người giao hàng này. Có thể đang được sử dụng trong đơn hàng.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}