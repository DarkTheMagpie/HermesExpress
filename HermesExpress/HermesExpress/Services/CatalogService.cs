
using HermesExpress.Models;
using HermesExpress.Repositories;
using HermesExpress.ViewModels;

namespace HermesExpress.Services
{
    public class CatalogService : ICatalogService
    {
        private readonly ICatalogRepository _repository;

        public CatalogService(ICatalogRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Restaurant>> GetRestaurantsAsync()
        {
            return await _repository.GetRestaurantsAsync();
        }

        public async Task<CatalogViewModel> GetCatalogAsync(
            int? categoryId,
            int? restaurantId,
            string? category,
            string? restaurant)
        {
            var categories =
                await _repository.GetCategoriesAsync();

            var restaurants =
                await _repository.GetRestaurantsAsync();

            if (!string.IsNullOrWhiteSpace(category))
            {
                categoryId = categories
                    .FirstOrDefault(c => c.Name == category)?.Id
                    ?? -1;
            }

            if (!string.IsNullOrWhiteSpace(restaurant))
            {
                restaurantId = restaurants
                    .FirstOrDefault(r => r.Name == restaurant)?.Id
                    ?? -1;
            }

            var products = await _repository
                .GetProductsAsync(categoryId, restaurantId);

            var title = "Что сегодня хочется?";

            if (restaurantId.HasValue)
            {
                title = restaurants
                    .FirstOrDefault(r => r.Id == restaurantId)?.Name
                    ?? "Ресторан не найден";
            }
            else if (categoryId.HasValue)
            {
                title = categories
                    .FirstOrDefault(c => c.Id == categoryId)?.Name
                    ?? "Категория не найдена";
            }

            return new CatalogViewModel
            {
                Products = products,
                Categories = categories,
                Restaurants = restaurants,
                CategoryId = categoryId,
                RestaurantId = restaurantId,
                Title = title
            };
        }

        public async Task<Restaurant?> GetRandomRestaurantAsync()
        {
            var restaurants =
                await _repository.GetRestaurantsAsync();

            if (restaurants.Count == 0)
            {
                return null;
            }

            int index = Random.Shared.Next(restaurants.Count);

            return restaurants[index];
        }
    }
}
