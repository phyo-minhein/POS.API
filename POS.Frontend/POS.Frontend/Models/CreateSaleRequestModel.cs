namespace POS.Frontend.Models;

public class CreateSaleRequestModel
{
    public List<SaleItemRequestModel> Items { get; set; } = [];
}

public class SaleItemRequestModel
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }
}
