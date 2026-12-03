
using HermesExpress.Data;
using HermesExpress.Enums;
using HermesExpress.Repositories;
using HermesExpress.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HermesExpress.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private readonly OrderRepository _repository;
        private readonly OrderStatusService _statusService;
        private readonly ApplicationDbContext _context;

        public AdminController(
            OrderRepository repository,
            OrderStatusService statusService,
            ApplicationDbContext context)
        {
            _repository = repository;
            _statusService = statusService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var orders = await _repository.GetAllAsync();

            ViewBag.Payments = await _context.Payments
                .AsNoTracking()
                .ToDictionaryAsync(p => p.OrderId);

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(
            int orderId,
            OrderStatus status)
        {
            var order = await _repository.GetAsync(orderId);

            if (order == null)
            {
                return NotFound();
            }

            if (!_statusService.CanChangeStatus(
                order.Status, status))
            {
                TempData["AdminMessage"] =
                    "Недопустимое изменение статуса.";

                return RedirectToAction(nameof(Index));
            }

            order.Status = status;

            var delivery = await _context.Deliveries
                .FirstOrDefaultAsync(d => d.OrderId == orderId);

            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderId == orderId);

            if (status == OrderStatus.Delivering &&
                delivery != null)
            {
                delivery.Status = DeliveryStatus.InTransit;
            }

            if (status == OrderStatus.Delivered)
            {
                if (delivery != null)
                {
                    delivery.Status = DeliveryStatus.Delivered;
                    delivery.DeliveredAt = DateTime.UtcNow;
                }

                if (payment != null &&
                    payment.Method == PaymentMethod.Cash &&
                    payment.Status == PaymentStatus.Pending)
                {
                    payment.Status = PaymentStatus.Paid;
                    payment.PaidAt = DateTime.UtcNow;
                }
            }

            if (status == OrderStatus.Cancelled)
            {
                if (delivery != null)
                {
                    delivery.Status = DeliveryStatus.Cancelled;
                }

                if (payment != null)
                {
                    payment.Status =
                        payment.Status == PaymentStatus.Paid
                        ? PaymentStatus.Refunded
                        : PaymentStatus.Cancelled;
                }
            }

            await _repository.SaveAsync();

            TempData["AdminMessage"] =
                $"Статус заказа №{orderId} обновлён.";

            return RedirectToAction(nameof(Index));
        }
    }
}
