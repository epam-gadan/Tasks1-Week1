using CartService.Application.Interfaces.Repositories;
using CartService.Domain.Entities;
using LiteDB;

namespace CartService.Infrastructure.Repositories;

public class LiteDbCartRepository : ICartRepository, IDisposable
{
    private readonly LiteDatabase _db;
    private readonly ILiteCollection<Cart> _collection;

    public LiteDbCartRepository(string connectionString)
    {
        _db = new LiteDatabase(connectionString);
        _collection = _db.GetCollection<Cart>("carts");
        _collection.EnsureIndex(c => c.Id, unique: true);
    }

    public Cart? GetById(string cartId)
        => _collection.FindOne(c => c.Id == cartId);

    public void Save(Cart cart)
        => _collection.Upsert(cart);

    public void Dispose()
        => _db.Dispose();
}
