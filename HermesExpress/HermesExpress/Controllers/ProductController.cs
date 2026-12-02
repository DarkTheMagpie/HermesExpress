
using Microsoft.AspNetCore.Mvc;
using HermesExpress.Models;

namespace HermesExpress.Controllers
{
    public class ProductController : Controller
    {

        private static List<Product> products = new List<Product>
        {
            // BURGER HOUSE
            new Product
            {
                Id = 1,
                Name = "Classic Burger",
                Description = "Классический бургер с говяжьей котлетой",
                Price = 1800,
                CategoryId = 1,
                RestaurantId = 1,
                IsAvailable = true
            },
            new Product
            {
                Id = 2,
                Name = "Cheeseburger",
                Description = "Бургер с сыром чеддер",
                Price = 2000,
                CategoryId = 1,
                RestaurantId = 1,
                IsAvailable = true
            },
            new Product
            {
                Id = 3,
                Name = "French Fries",
                Description = "Картофель фри",
                Price = 900,
                CategoryId = 3,
                RestaurantId = 1,
                IsAvailable = true
            },

            // PIZZA TIME
            new Product
            {
                Id = 4,
                Name = "Margherita",
                Description = "Пицца с томатами и моцареллой",
                Price = 2500,
                CategoryId = 2,
                RestaurantId = 2,
                IsAvailable = true
            },
            new Product
            {
                Id = 5,
                Name = "Pepperoni",
                Description = "Пицца с пепперони и сыром",
                Price = 3200,
                CategoryId = 2,
                RestaurantId = 2,
                IsAvailable = true
            },
            new Product
            {
                Id = 6,
                Name = "Carbonara",
                Description = "Паста с беконом и сливочным соусом",
                Price = 2800,
                CategoryId = 4,
                RestaurantId = 2,
                IsAvailable = true
            },

            // SUSHI WORLD
            new Product
            {
                Id = 7,
                Name = "Philadelphia",
                Description = "Роллы с лососем и сливочным сыром",
                Price = 3500,
                CategoryId = 5,
                RestaurantId = 3,
                IsAvailable = true
            },
            new Product
            {
                Id = 8,
                Name = "California",
                Description = "Роллы с крабом и огурцом",
                Price = 2900,
                CategoryId = 5,
                RestaurantId = 3,
                IsAvailable = true
            },
            new Product
            {
                Id = 9,
                Name = "Dragon Roll",
                Description = "Роллы с угрем и авокадо",
                Price = 4200,
                CategoryId = 5,
                RestaurantId = 3,
                IsAvailable = true
            },

            // CHICKEN POINT
            new Product
            {
                Id = 10,
                Name = "Chicken Wings",
                Description = "Острые куриные крылышки",
                Price = 2400,
                CategoryId = 6,
                RestaurantId = 4,
                IsAvailable = true
            },
            new Product
            {
                Id = 11,
                Name = "Chicken Nuggets",
                Description = "Куриные наггетсы",
                Price = 1600,
                CategoryId = 6,
                RestaurantId = 4,
                IsAvailable = true
            },

            // GREEN BOWL
            new Product
            {
                Id = 12,
                Name = "Caesar Salad",
                Description = "Салат Цезарь с курицей",
                Price = 2200,
                CategoryId = 7,
                RestaurantId = 5,
                IsAvailable = true
            },
            new Product
            {
                Id = 13,
                Name = "Avocado Bowl",
                Description = "Боул с авокадо и овощами",
                Price = 2700,
                CategoryId = 7,
                RestaurantId = 5,
                IsAvailable = true
            },

            // SWEET DREAMS
            new Product
            {
                Id = 14,
                Name = "Chocolate Cake",
                Description = "Шоколадный торт",
                Price = 1800,
                CategoryId = 8,
                RestaurantId = 6,
                IsAvailable = true
            },
            new Product
            {
                Id = 15,
                Name = "Cheesecake",
                Description = "Классический чизкейк",
                Price = 2000,
                CategoryId = 8,
                RestaurantId = 6,
                IsAvailable = true
            }
        };


        // GET: Product
        public IActionResult Index()
        {
            return View(products);
        }

        // GET: Product/Details/1
        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Product/ByRestaurant/1
        public IActionResult ByRestaurant(int restaurantId)
        {
            var restaurantProducts = products
                .Where(p => p.RestaurantId == restaurantId && p.IsAvailable)
                .ToList();

            return View(restaurantProducts);
        }
    }
}
