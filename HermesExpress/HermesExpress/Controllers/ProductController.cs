
using HermesExpress.Services;
using Microsoft.AspNetCore.Mvc;

namespace HermesExpress.Controllers
{
    public class ProductController : Controller
    {
        private readonly ICatalogService _catalogService;

        public ProductController(
            ICatalogService catalogService)
        {
            _catalogService = catalogService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int? categoryId,
            int? restaurantId,
            string? category,
            string? restaurant)
        {
            var model = await _catalogService.GetCatalogAsync(
                categoryId,
                restaurantId,
                category,
                restaurant);

            return View(model);
        }
    }
}
