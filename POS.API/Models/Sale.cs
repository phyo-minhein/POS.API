using System;
using System.Collections.Generic;

namespace POS.Models;

public class Sale
{
    public int BusinessId { get; set; }

    public int SaleId { get; set; }

    public int? CashierId { get; set; }

    public User? Cashier { get; set; }

    public DateTime Date { get; set; }

    public string InvoiceNo { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
}
