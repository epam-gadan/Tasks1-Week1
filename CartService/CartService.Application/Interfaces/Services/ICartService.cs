using CartService.Domain.Entities;

namespace CartService.Application.Interfaces.Services;

public interface ICartService
{
    IReadOnlyList<CartItem> GetItems(string cartId);
    void AddItem(string cartId, CartItem item);
    void RemoveItem(string cartId, int itemId);
}
