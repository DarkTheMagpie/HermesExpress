
using System.Security.Claims;
using HermesExpress.Enums;
using HermesExpress.Repositories;
using HermesExpress.Services;
using HermesExpress.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HermesExpress.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly OrderRepository _repository;

        private readonly CartService _cartService;

        private readonly CheckoutService _checkoutService;

        public OrderController(
            OrderRepository repository,
            CartService cartService,
            CheckoutService checkoutService)
        {
            _repository = repository;
            _cartService = cartService;
            _checkoutService = checkoutService;
        }

        private int GetUserId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var orders = await _repository
                .GetUserOrdersAsync(GetUserId());

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cart = await _cartService.GetAsync(GetUserId());

            if (cart.Items.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            ViewBag.Total = cart.Total;

            return View(new CheckoutViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(
            CheckoutViewModel model)
        {
            var cart = await _cartService.GetAsync(GetUserId());

            ViewBag.Total = cart.Total;

            if (model.PaymentMethod != PaymentMethod.Cash &&
                model.PaymentMethod != PaymentMethod.Card)
            {
                ModelState.AddModelError(
                    nameof(model.PaymentMethod),
                    "Выберите способ оплаты.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int? orderId;

            try
            {
                orderId = await _checkoutService.CreateOrderAsync(
                    GetUserId(),
                    model.DeliveryAddress.Trim(),
                    model.PaymentMethod);
            }
            catch (Exception ex) when (
                ex is Microsoft.EntityFrameworkCore.DbUpdateException ||
                ex is Npgsql.PostgresException)
            {
                ModelState.AddModelError("",
                    "Не удалось сохранить заказ. Попробуйте ещё раз.");

                return View(model);
            }

            if (orderId == null)
            {
                ModelState.AddModelError("",
                    "Корзина пуста или некоторые блюда недоступны.");

                return View(model);
            }

            TempData["OrderMessage"] =
                model.PaymentMethod == PaymentMethod.Card
                ? $"Заказ №{orderId} оформлен! Тестовая оплата прошла успешно."
                : $"Заказ №{orderId} успешно оформлен!";

            return RedirectToAction(nameof(Index));
        }
    }
}
