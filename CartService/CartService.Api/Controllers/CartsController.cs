using CartService.Api.DTOs;
using CartService.Application.Interfaces.Services;
using CartService.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CartService.Api.Controllers;

[ApiController]
[Route("api/carts")]
public class CartsController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartsController(ICartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>Gets all items in the specified cart.</summary>
    [HttpGet("{cartId}/items")]
    [ProducesResponseType(typeof(IReadOnlyList<CartItemResponse>), StatusCodes.Status200OK)]
    public IActionResult GetItems(string cartId)
    {
        var items = _cartService.GetItems(cartId);
        var response = items.Select(MapToResponse).ToList();
        return Ok(response);
    }

    /// <summary>Adds an item to the cart. If the item already exists, its quantity is merged.</summary>
    [HttpPost("{cartId}/items")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult AddItem(string cartId, [FromBody] AddCartItemRequest request)
    {
        var item = MapToEntity(request);
        _cartService.AddItem(cartId, item);
        return NoContent();
    }

    /// <summary>Removes an item from the cart by its id.</summary>
    [HttpDelete("{cartId}/items/{itemId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult RemoveItem(string cartId, int itemId)
    {
        _cartService.RemoveItem(cartId, itemId);
        return NoContent();
    }

    private static CartItemResponse MapToResponse(CartItem item) => new()
    {
        Id = item.Id,
        Name = item.Name,
        Price = item.Price,
        Quantity = item.Quantity,
        Image = item.Image is null ? null : new CartItemImageDto
        {
            Url = item.Image.Url,
            AltText = item.Image.AltText
        }
    };

    private static CartItem MapToEntity(AddCartItemRequest r) => new()
    {
        Id = r.Id,
        Name = r.Name,
        Price = r.Price,
        Quantity = r.Quantity,
        Image = r.Image is null ? null : new CartItemImage
        {
            Url = r.Image.Url,
            AltText = r.Image.AltText
        }
    };
}
