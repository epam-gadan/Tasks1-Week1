using CartService.Application.Interfaces.Repositories;
using CartService.Application.Interfaces.Services;
using CartService.Domain.Entities;

namespace CartService.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _repository;

    public CartService(ICartRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<CartItem> GetItems(string cartId)
    {
        var cart = _repository.GetById(cartId);
        return cart?.Items ?? new List<CartItem>();
    }

    public void AddItem(string cartId, CartItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Name))
            throw new ArgumentException("Item name is required.", nameof(item));
        if (item.Price < 0)
            throw new ArgumentException("Item price must be non-negative.", nameof(item));

        var cart = _repository.GetById(cartId) ?? new Cart { Id = cartId };

        var existing = cart.Items.FirstOrDefault(i => i.Id == item.Id);
        if (existing is not null)
            existing.Quantity += item.Quantity;
        else
            cart.Items.Add(item);

        _repository.Save(cart);
    }

    public void RemoveItem(string cartId, int itemId)
    {
        var cart = _repository.GetById(cartId);
        if (cart is null) return;

        cart.Items.RemoveAll(i => i.Id == itemId);
        _repository.Save(cart);
    }
}
