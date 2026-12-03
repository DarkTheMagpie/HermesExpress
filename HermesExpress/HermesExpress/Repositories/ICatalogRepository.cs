
using HermesExpress.Models;

namespace HermesExpress.Repositories
{
    public interface ICatalogRepository
    {
        Task<List<Restaurant>> GetRestaurantsAsync();

        Task<List<Category>> GetCategoriesAsync();

        Task<List<Product>> GetProductsAsync(
            int? categoryId = null,
            int? restaurantId = null);

        Task<Restaurant?> GetRestaurantAsync(int id);
    }
}
