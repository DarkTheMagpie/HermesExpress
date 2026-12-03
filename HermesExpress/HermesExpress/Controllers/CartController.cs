
using System.Security.Claims;
using HermesExpress.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HermesExpress.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await _cartService.GetAsync(GetUserId());

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId)
        {
            bool added = await _cartService
                .AddAsync(GetUserId(), productId);

            TempData["CartMessage"] = added
                ? "Блюдо добавлено в корзину! 🍊"
                : "Не удалось добавить блюдо.";

            return RedirectToAction("Index", "Product");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeQuantity(
            int itemId,
            int change)
        {
            await _cartService.ChangeQuantityAsync(
                GetUserId(), itemId, change);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int itemId)
        {
            await _cartService.RemoveAsync(
                GetUserId(), itemId);

            return RedirectToAction(nameof(Index));
        }
    }
}
