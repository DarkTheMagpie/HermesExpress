
using HermesExpress.Models;

namespace HermesExpress.ViewModels
{
    public class CatalogViewModel
    {
        public List<Product> Products { get; set; } = new();

        public List<Category> Categories { get; set; } = new();

        public List<Restaurant> Restaurants { get; set; } = new();

        public int? CategoryId { get; set; }

        public int? RestaurantId { get; set; }

        public string Title { get; set; } = "Меню";
    }
}
