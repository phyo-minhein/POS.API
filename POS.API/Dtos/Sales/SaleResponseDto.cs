namespace POS.API.Dtos.Sales;

public class SaleResponseDto
{
    public int SaleId { get; set; }

    public string InvoiceNo { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public decimal Total { get; set; }

    public List<SaleItemResponseDto> Items { get; set; } = [];
}

public class SaleItemResponseDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }
}
