using CartService.Domain.Entities;
using CartService.Infrastructure.Repositories;
using FluentAssertions;

namespace CartService.Tests.Integration;

public class LiteDbCartRepositoryTests : IDisposable
{
    private readonly string _dbPath;
    private readonly LiteDbCartRepository _sut;

    public LiteDbCartRepositoryTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"cart_test_{Guid.NewGuid()}.db");
        _sut = new LiteDbCartRepository(_dbPath);
    }

    [Fact]
    public void GetById_ReturnsNull_WhenCartNotFound()
    {
        _sut.GetById("nonexistent").Should().BeNull();
    }

    [Fact]
    public void Save_And_GetById_RoundTrip()
    {
        var cart = new Cart
        {
            Id = "cart-integration-01",
            Items = new List<CartItem>
            {
                new()
                {
                    Id = 10,
                    Name = "Laptop",
                    Price = 999.99m,
                    Quantity = 1,
                    Image = new CartItemImage { Url = "https://example.com/img.jpg", AltText = "Laptop" }
                }
            }
        };

        _sut.Save(cart);
        var loaded = _sut.GetById(cart.Id);

        loaded.Should().NotBeNull();
        loaded!.Items.Should().HaveCount(1);
        loaded.Items[0].Name.Should().Be("Laptop");
        loaded.Items[0].Price.Should().Be(999.99m);
        loaded.Items[0].Image!.AltText.Should().Be("Laptop");
    }

    [Fact]
    public void Save_Upserts_ExistingCart()
    {
        var cart = new Cart { Id = "cart-upsert", Items = new List<CartItem>() };
        _sut.Save(cart);

        cart.Items.Add(new CartItem { Id = 1, Name = "Book", Price = 12m, Quantity = 2 });
        _sut.Save(cart);

        var loaded = _sut.GetById(cart.Id);
        loaded!.Items.Should().HaveCount(1);
        loaded.Items[0].Name.Should().Be("Book");
    }

    public void Dispose()
    {
        _sut.Dispose();
        if (File.Exists(_dbPath)) File.Delete(_dbPath);
    }
}
