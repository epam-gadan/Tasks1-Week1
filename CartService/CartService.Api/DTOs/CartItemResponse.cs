namespace CartService.Api.DTOs;

public class CartItemResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public CartItemImageDto? Image { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
