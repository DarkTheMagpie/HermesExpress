
using Microsoft.AspNetCore.Mvc;
using HermesExpress.Models;

namespace HermesExpress.Controllers
{
    public class RestaurantController : Controller
    {
        // Временный список ресторанов

        private static List<Restaurant> restaurants = new List<Restaurant>
        {
            new Restaurant
            {
                Id = 1,
                Name = "Burger House",
                Description = "Бургеры, картофель фри и закуски",
                Address = "Алматы, проспект Абая, 15",
                Rating = 4.8,
                IsActive = true
            },
            new Restaurant
            {
                Id = 2,
                Name = "Pizza Time",
                Description = "Итальянская пицца и паста",
                Address = "Алматы, улица Сатпаева, 22",
                Rating = 4.6,
                IsActive = true
            },
            new Restaurant
            {
                Id = 3,
                Name = "Sushi World",
                Description = "Суши, роллы и японская кухня",
                Address = "Алматы, улица Достык, 45",
                Rating = 4.9,
                IsActive = true
            },
            new Restaurant
            {
                Id = 4,
                Name = "Chicken Point",
                Description = "Курица, наггетсы и фастфуд",
                Address = "Алматы, улица Толе би, 30",
                Rating = 4.5,
                IsActive = true
            },
            new Restaurant
            {
                Id = 5,
                Name = "Green Bowl",
                Description = "Полезная еда, салаты и боулы",
                Address = "Алматы, улица Жибек Жолы, 18",
                Rating = 4.7,
                IsActive = true
            },
            new Restaurant
            {
                Id = 6,
                Name = "Sweet Dreams",
                Description = "Десерты, торты и выпечка",
                Address = "Алматы, улица Кабанбай батыра, 12",
                Rating = 4.9,
                IsActive = true
            }
        };


        // GET: Restaurant
        public IActionResult Index()
        {
            return View(restaurants);
        }

        // GET: Restaurant/Details/1
        public IActionResult Details(int id)
        {
            var restaurant = restaurants.FirstOrDefault(r => r.Id == id);

            if (restaurant == null)
            {
                return NotFound();
            }

            return View(restaurant);
        }
    }
}
