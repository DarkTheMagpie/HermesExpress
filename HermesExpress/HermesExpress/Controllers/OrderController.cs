
using Microsoft.AspNetCore.Mvc;
using HermesExpress.Models;
using HermesExpress.Enums;
using HermesExpress.DTOs;
using HermesExpress.Services;

namespace HermesExpress.Controllers
{
    public class OrderController : Controller
    {

        private static List<Order> orders = new List<Order>
        {
            new Order
            {
                Id = 1,
                UserId = 1,
                OrderDate = DateTime.UtcNow.AddDays(-2),
                TotalPrice = 3800,
                DeliveryAddress = "Алматы, улица Абая, 10",
                Status = OrderStatus.Delivered
            },
            new Order
            {
                Id = 2,
                UserId = 2,
                OrderDate = DateTime.UtcNow.AddHours(-3),
                TotalPrice = 5700,
                DeliveryAddress = "Алматы, улица Сатпаева, 25",
                Status = OrderStatus.Preparing
            },
            new Order
            {
                Id = 3,
                UserId = 1,
                OrderDate = DateTime.UtcNow.AddMinutes(-30),
                TotalPrice = 3500,
                DeliveryAddress = "Алматы, улица Достык, 40",
                Status = OrderStatus.Pending
            }
        };


        private static List<OrderItem> orderItems = new List<OrderItem>
        {
            new OrderItem
            {
                Id = 1,
                OrderId = 1,
                ProductId = 1,
                Quantity = 1,
                Price = 1800
            },
            new OrderItem
            {
                Id = 2,
                OrderId = 1,
                ProductId = 3,
                Quantity = 2,
                Price = 1000
            },
            new OrderItem
            {
                Id = 3,
                OrderId = 2,
                ProductId = 5,
                Quantity = 1,
                Price = 3200
            },
            new OrderItem
            {
                Id = 4,
                OrderId = 2,
                ProductId = 6,
                Quantity = 1,
                Price = 2500
            },
            new OrderItem
            {
                Id = 5,
                OrderId = 3,
                ProductId = 7,
                Quantity = 1,
                Price = 3500
            }
        };


        private readonly OrderService _orderService;

        public OrderController()
        {
            _orderService = new OrderService();
        }

        // GET: Order
        public IActionResult Index()
        {
            return View(orders);
        }

        // GET: Order/Details/1
        public IActionResult Details(int id)
        {
            var order = orders.FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            var items = orderItems
                .Where(i => i.OrderId == id)
                .ToList();

            ViewBag.Items = items;

            return View(order);
        }

        // POST: Order/Create
        [HttpPost]
        public IActionResult Create(CreateOrderDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0 ||
                string.IsNullOrWhiteSpace(dto.DeliveryAddress))
            {
                return BadRequest("Некорректные данные заказа.");
            }

            var newOrderItems = dto.Items.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = 0
            }).ToList();

            var order = new Order
            {
                Id = orders.Count + 1,
                UserId = dto.UserId,
                OrderDate = DateTime.UtcNow,
                DeliveryAddress = dto.DeliveryAddress,
                Status = OrderStatus.Pending,
                TotalPrice = _orderService.CalculateTotalPrice(newOrderItems)
            };

            orders.Add(order);

            foreach (var item in newOrderItems)
            {
                item.Id = orderItems.Count + 1;
                item.OrderId = order.Id;
                orderItems.Add(item);
            }

            return RedirectToAction("Index");
        }
    }
}
