
using HermesExpress.Services;
using Microsoft.AspNetCore.Mvc;

namespace HermesExpress.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly ICatalogService _catalogService;

        public RestaurantController(
            ICatalogService catalogService)
        {
            _catalogService = catalogService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var restaurants =
                await _catalogService.GetRestaurantsAsync();

            return View(restaurants);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            return RedirectToAction(
                "Index",
                "Product",
                new { restaurantId = id });
        }

        // Довериться Гермесу!
        [HttpGet]
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public async Task<IActionResult> RandomRestaurant()
        {
            var restaurant = await _catalogService
                .GetRandomRestaurantAsync();

            if (restaurant == null)
            {
                return RedirectToAction(nameof(Index));
            }

            TempData["LuckyMessage"] =
                $"Гермес выбрал для тебя {restaurant.Name}!";

            return RedirectToAction(
                "Index",
                "Product",
                new { restaurantId = restaurant.Id });
        }
    }
}
