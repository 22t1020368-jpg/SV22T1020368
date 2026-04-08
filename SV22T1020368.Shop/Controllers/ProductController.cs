using Microsoft.AspNetCore.Mvc;
using SV22T1020368.BusinessLayers;
using SV22T1020368.Models.Catalog;
using SV22T1020368.Models.Common;

namespace SV22T1020368.Shop.Controllers
{
    /// <summary>
    /// Controller hi?n th? danh sách và chi ti?t s?n ph?m phía Shop
    /// </summary>
    public class ProductController : Controller
    {
        private const int PAGE_SIZE = 12;

        #region PRIVATE HELPERS

        /// <summary>
        /// T?o object ?i?u ki?n tìm ki?m s?n ph?m
        /// </summary>
        private ProductSearchInput BuildSearchInput(string? search, int categoryId, decimal minPrice, decimal maxPrice, int page)
        {
            return new ProductSearchInput
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = search ?? "",
                CategoryID = categoryId,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };
        }

        /// <summary>
        /// Load danh sách lo?i hàng
        /// </summary>
        private async Task<List<Category>> GetCategories()
        {
            var result = await CatalogDataService.ListCategoriesAsync(
                new PaginationSearchInput { Page = 1, PageSize = 200 });

            return result.DataItems;
        }

        #endregion

        // ================= DANH SÁCH S?N PH?M =================

        /// <summary>
        /// Hi?n th? danh sách s?n ph?m (có tìm ki?m + phân trang)
        /// </summary>
        public async Task<IActionResult> Index(string? search, int categoryId = 0, decimal minPrice = 0, decimal maxPrice = 0, int page = 1)
        {
            // 1. T?o ?i?u ki?n tìm ki?m
            var input = BuildSearchInput(search, categoryId, minPrice, maxPrice, page);

            // 2. L?y d? li?u
            var data = await CatalogDataService.ListProductsAsync(input);

            // 3. ?? d? li?u sang View
            ViewBag.SearchInput = input;
            ViewBag.Categories = await GetCategories();

            return View(data);
        }

        // ================= CHI TI?T S?N PH?M =================

        /// <summary>
        /// Hi?n th? chi ti?t s?n ph?m
        /// </summary>
        public async Task<IActionResult> Detail(int id)
        {
            // 1. L?y s?n ph?m
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null)
                return RedirectToAction("Index");

            // 2. Load d? li?u ph?
            ViewBag.Photos = await CatalogDataService.ListPhotosAsync(id);
            ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(id);

            return View(product);
        }
    }
}