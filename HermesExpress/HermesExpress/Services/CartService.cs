
using HermesExpress.Models;
using HermesExpress.Repositories;
using HermesExpress.ViewModels;

namespace HermesExpress.Services
{
    public class CartService
    {
        private readonly CartRepository _repository;

        private readonly DeliveryPriceService _delivery;

        public CartService(
            CartRepository repository,
            DeliveryPriceService delivery)
        {
            _repository = repository;
            _delivery = delivery;
        }

        public async Task<CartViewModel> GetAsync(int userId)
        {
            var cart = await _repository.GetCartAsync(userId);

            var model = new CartViewModel();

            if (cart == null)
            {
                return model;
            }

            model.Items = cart.CartItems
                .Select(i => new CartItemViewModel
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Price = i.Product.Price,
                    Quantity = i.Quantity
                })
                .ToList();

            model.DeliveryPrice = model.Items.Count == 0
                ? 0
                : _delivery.Calculate(model.Subtotal);

            return model;
        }

        public async Task<bool> AddAsync(
            int userId,
            int productId)
        {
            var product = await _repository
                .GetProductAsync(productId);

            if (product == null)
            {
                return false;
            }

            var cart = await _repository.GetCartAsync(userId)
                ?? await _repository.CreateCartAsync(userId);

            var item = cart.CartItems
                .FirstOrDefault(i => i.ProductId == productId);

            if (item == null)
            {
                _repository.AddItem(new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = 1
                });
            }
            else
            {
                if (item.Quantity >= 100)
                {
                    return false;
                }

                item.Quantity++;
            }

            await _repository.SaveAsync();

            return true;
        }

        public async Task ChangeQuantityAsync(
            int userId,
            int itemId,
            int change)
        {
            if (change != 1 && change != -1)
            {
                return;
            }

            var cart = await _repository.GetCartAsync(userId);

            var item = cart?.CartItems
                .FirstOrDefault(i => i.Id == itemId);

            if (item == null)
            {
                return;
            }

            int quantity = item.Quantity + change;

            if (quantity <= 0)
            {
                _repository.RemoveItem(item);
            }
            else
            {
                item.Quantity = Math.Min(quantity, 100);
            }

            await _repository.SaveAsync();
        }

        public async Task RemoveAsync(
            int userId,
            int itemId)
        {
            var cart = await _repository.GetCartAsync(userId);

            var item = cart?.CartItems
                .FirstOrDefault(i => i.Id == itemId);

            if (item != null)
            {
                _repository.RemoveItem(item);

                await _repository.SaveAsync();
            }
        }
    }
}
