
using HermesExpress.Models;
using HermesExpress.ViewModels;

namespace HermesExpress.Services
{
    public interface ICatalogService
    {
        Task<List<Restaurant>> GetRestaurantsAsync();

        Task<CatalogViewModel> GetCatalogAsync(
            int? categoryId,
            int? restaurantId,
            string? category,
            string? restaurant);

        Task<Restaurant?> GetRandomRestaurantAsync();
    }
}
