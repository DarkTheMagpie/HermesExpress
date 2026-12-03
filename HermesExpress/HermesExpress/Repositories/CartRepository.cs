
using HermesExpress.Data;
using HermesExpress.Models;
using Microsoft.EntityFrameworkCore;

namespace HermesExpress.Repositories
{
    public class CartRepository
    {
        private readonly ApplicationDbContext _context;

        public CartRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Cart?> GetCartAsync(int userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Cart> CreateCartAsync(int userId)
        {
            var cart = new Cart
            {
                UserId = userId
            };

            _context.Carts.Add(cart);

            await _context.SaveChangesAsync();

            return cart;
        }

        public async Task<Product?> GetProductAsync(int id)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p =>
                    p.Id == id &&
                    p.IsAvailable &&
                    _context.Restaurants.Any(r =>
                        r.Id == p.RestaurantId &&
                        r.IsActive));
        }

        public void AddItem(CartItem item)
        {
            _context.CartItems.Add(item);
        }

        public void RemoveItem(CartItem item)
        {
            _context.CartItems.Remove(item);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
