using System.ComponentModel.DataAnnotations;

namespace CartService.Api.DTOs;

public class AddCartItemRequest
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Id must be a positive integer.")]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public CartItemImageDto? Image { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;
}
