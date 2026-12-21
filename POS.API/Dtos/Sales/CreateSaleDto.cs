using System.ComponentModel.DataAnnotations;

namespace POS.API.Dtos.Sales;

public class CreateSaleDto
{
    [Required]
    [MinLength(1, ErrorMessage = "Add at least one product to the sale.")]
    public List<SaleItemRequestDto> Items { get; set; } = [];
}

public class SaleItemRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a valid product.")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least one.")]
    public int Quantity { get; set; }
}
