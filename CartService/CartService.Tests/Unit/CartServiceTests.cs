using CartService.Application.Interfaces.Repositories;
using CartService.Application.Services;
using CartService.Domain.Entities;
using FluentAssertions;
using Moq;

namespace CartService.Tests.Unit;

public class CartServiceTests
{
    private readonly Mock<ICartRepository> _repoMock = new();
    private readonly CartService.Application.Services.CartService _sut;
    private const string CartId = "cart-001";

    public CartServiceTests()
    {
        _sut = new CartService.Application.Services.CartService(_repoMock.Object);
    }

    [Fact]
    public void GetItems_ReturnsEmpty_WhenCartDoesNotExist()
    {
        _repoMock.Setup(r => r.GetById(CartId)).Returns((Cart?)null);

        var items = _sut.GetItems(CartId);

        items.Should().BeEmpty();
    }

    [Fact]
    public void AddItem_SavesNewCart_WhenCartDoesNotExist()
    {
        _repoMock.Setup(r => r.GetById(CartId)).Returns((Cart?)null);
        var item = new CartItem { Id = 1, Name = "Widget", Price = 9.99m, Quantity = 1 };

        _sut.AddItem(CartId, item);

        _repoMock.Verify(r => r.Save(It.Is<Cart>(c =>
            c.Id == CartId && c.Items.Count == 1 && c.Items[0].Id == 1)), Times.Once);
    }

    [Fact]
    public void AddItem_MergesQuantity_WhenItemAlreadyExists()
    {
        var existingCart = new Cart
        {
            Id = CartId,
            Items = new List<CartItem> { new() { Id = 1, Name = "Widget", Price = 9.99m, Quantity = 2 } }
        };
        _repoMock.Setup(r => r.GetById(CartId)).Returns(existingCart);

        _sut.AddItem(CartId, new CartItem { Id = 1, Name = "Widget", Price = 9.99m, Quantity = 3 });

        _repoMock.Verify(r => r.Save(It.Is<Cart>(c =>
            c.Items[0].Quantity == 5)), Times.Once);
    }

    [Fact]
    public void AddItem_Throws_WhenNameIsEmpty()
    {
        var act = () => _sut.AddItem(CartId, new CartItem { Id = 1, Name = "", Price = 5m, Quantity = 1 });

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AddItem_Throws_WhenPriceIsNegative()
    {
        var act = () => _sut.AddItem(CartId, new CartItem { Id = 1, Name = "Bad", Price = -1m, Quantity = 1 });

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void RemoveItem_RemovesCorrectItem()
    {
        var cart = new Cart
        {
            Id = CartId,
            Items = new List<CartItem>
            {
                new() { Id = 1, Name = "A", Price = 1m, Quantity = 1 },
                new() { Id = 2, Name = "B", Price = 2m, Quantity = 1 }
            }
        };
        _repoMock.Setup(r => r.GetById(CartId)).Returns(cart);

        _sut.RemoveItem(CartId, 1);

        _repoMock.Verify(r => r.Save(It.Is<Cart>(c =>
            c.Items.Count == 1 && c.Items[0].Id == 2)), Times.Once);
    }

    [Fact]
    public void RemoveItem_DoesNothing_WhenCartDoesNotExist()
    {
        _repoMock.Setup(r => r.GetById(CartId)).Returns((Cart?)null);

        var act = () => _sut.RemoveItem(CartId, 99);

        act.Should().NotThrow();
        _repoMock.Verify(r => r.Save(It.IsAny<Cart>()), Times.Never);
    }
}
