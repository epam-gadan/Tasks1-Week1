using CartService.Domain.Entities;

namespace CartService.Application.Interfaces.Repositories;

public interface ICartRepository
{
    Cart? GetById(string cartId);
    void Save(Cart cart);
}
