
using HermesExpress.Data;
using HermesExpress.Models;
using Microsoft.EntityFrameworkCore;

namespace HermesExpress.Repositories
{
    public class CatalogRepository : ICatalogRepository
    {
        private readonly ApplicationDbContext _context;

        public CatalogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Restaurant>> GetRestaurantsAsync()
        {
            return await _context.Restaurants
                .AsNoTracking()
                .Where(r => r.IsActive)
                .OrderBy(r => r.Name)
                .ToListAsync();
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductsAsync(
            int? categoryId = null,
            int? restaurantId = null)
        {
            var query = _context.Products
                .AsNoTracking()
                .Where(p => p.IsAvailable &&
                    _context.Restaurants.Any(r =>
                        r.Id == p.RestaurantId && r.IsActive));

            if (categoryId.HasValue)
            {
                query = query.Where(p =>
                    p.CategoryId == categoryId.Value);
            }

            if (restaurantId.HasValue)
            {
                query = query.Where(p =>
                    p.RestaurantId == restaurantId.Value);
            }

            return await query
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Restaurant?> GetRestaurantAsync(int id)
        {
            return await _context.Restaurants
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.Id == id && r.IsActive);
        }
    }
}
