using System.Globalization;
using Microsoft.EntityFrameworkCore;
using POS.API.Dtos.Sales;
using POS.API.ViewModels;
using POS.Data;
using POS.Models;

namespace POS.API.Services;

public class SaleService
{
    private const decimal MaxSaleAmount = 999_999_999m;
    private const string MaxSaleAmountError = "The sale total cannot exceed 999,999,999 MMK.";

    private readonly AppDbContext _db;

    public SaleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<SaleViewModel>>> GetSalesAsync()
    {
        Result<List<SaleViewModel>> model;
        var list = await _db.Sales.AsNoTracking()
            .Select(x => new SaleViewModel
            {
                SaleId = x.SaleId,
                Date = x.Date,
                InvoiceNo = x.InvoiceNo,
                Amount = x.Amount,
                SaleDetails = x.SaleDetails
                    .Select(d => new SaleDetailViewModel
                    {
                        SaleId = d.SaleId,
                        Lno = d.Lno,
                        ProductId = d.ProductId,
                        Quantity = d.Quantity,
                        Price = d.Price
                    })
                    .ToList()
            })
            .ToListAsync();
        model = Result<List<SaleViewModel>>.Success("Sales retrieved successfully", list);
        return model;
    }

    public async Task<Result<SaleViewModel>> GetSaleAsync(int id)
    {
        Result<SaleViewModel> model;
        var entity = await _db.Sales
            .AsNoTracking()
            .Where(x => x.SaleId == id)
            .Select(x => new SaleViewModel
            {
                SaleId = x.SaleId,
                Date = x.Date,
                InvoiceNo = x.InvoiceNo,
                Amount = x.Amount,
                SaleDetails = x.SaleDetails
                    .Select(d => new SaleDetailViewModel
                    {
                        SaleId = d.SaleId,
                        Lno = d.Lno,
                        ProductId = d.ProductId,
                        Quantity = d.Quantity,
                        Price = d.Price
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
        if (entity is null)
        {
            model = Result<SaleViewModel>.ValidationError("Sale not found");
            goto Response;
        }
        model = Result<SaleViewModel>.Success("Sale retrieved successfully", entity);

        Response:
        return model;
    }

    public async Task<Result<SaleResponseDto>> CreateSaleAsync(
        CreateSaleDto request, int cashierId, CancellationToken cancellationToken)
    {
        if (request.Items.Any(item => item is null))
        {
            return Result<SaleResponseDto>.ValidationError("Every sale item must specify a product and quantity.");
        }

        var productIds = request.Items.Select(item => item.ProductId).Distinct().ToList();
        if (productIds.Count != request.Items.Count)
        {
            return Result<SaleResponseDto>.ValidationError("Combine quantities for the same product on one line.");
        }

        var cashierExists = cashierId > 0 && await _db.Users.AnyAsync(
            user => user.Id == cashierId && user.BusinessId == _db.CurrentBusinessId && user.IsActive,
            cancellationToken);
        if (!cashierExists)
        {
            return Result<SaleResponseDto>.ValidationError("Your account is no longer active for this business.");
        }

        var products = await _db.Products.AsNoTracking()
            .Where(product => productIds.Contains(product.ProductId))
            .ToDictionaryAsync(product => product.ProductId, cancellationToken);
        if (products.Count != productIds.Count)
        {
            return Result<SaleResponseDto>.ValidationError("One or more products do not exist in your business.");
        }

        var sale = new Sale
        {
            BusinessId = _db.CurrentBusinessId,
            CashierId = cashierId,
            Date = DateTime.UtcNow
        };
        var items = new List<SaleItemResponseDto>();
        foreach (var item in request.Items)
        {
            var product = products[item.ProductId];
            if (product.StockQuantity < item.Quantity)
            {
                return Result<SaleResponseDto>.ConflictError(
                    $"Only {product.StockQuantity} of {product.ProductName} are in stock.");
            }

            var lineTotal = item.Quantity * product.Price;
            sale.Amount += lineTotal;
            sale.SaleDetails.Add(new SaleDetail
            {
                BusinessId = sale.BusinessId,
                Lno = sale.SaleDetails.Count + 1,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = product.Price
            });
            items.Add(new SaleItemResponseDto
            {
                ProductId = item.ProductId,
                ProductName = product.ProductName,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                LineTotal = lineTotal
            });
        }

        if (sale.Amount > MaxSaleAmount)
        {
            return Result<SaleResponseDto>.ValidationError(MaxSaleAmountError);
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        // Deduct stock in the same order for every sale, even when carts list products differently.
        foreach (var detail in sale.SaleDetails.OrderBy(detail => detail.ProductId))
        {
            var updated = await _db.Products
                .Where(product => product.ProductId == detail.ProductId &&
                                  product.StockQuantity >= detail.Quantity &&
                                  product.Price == detail.Price)
                .ExecuteUpdateAsync(setters => setters.SetProperty(
                    product => product.StockQuantity, product => product.StockQuantity - detail.Quantity),
                    cancellationToken);

            if (updated == 0)
            {
                return Result<SaleResponseDto>.ConflictError(
                    $"The price or stock changed for {products[detail.ProductId].ProductName}. Review the cart and try again.");
            }
        }

        _db.Sales.Add(sale);
        await _db.SaveChangesAsync(cancellationToken);

        sale.InvoiceNo = "INV-" + sale.SaleId.ToString("D10", CultureInfo.InvariantCulture);
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Result<SaleResponseDto>.Success("Sale created successfully", new SaleResponseDto
        {
            SaleId = sale.SaleId,
            InvoiceNo = sale.InvoiceNo,
            Date = sale.Date,
            Total = sale.Amount,
            Items = items
        });
    }

    public async Task<Result<SaleViewModel>> UpdateSaleAsync(int id, SaleViewModel sale)
    {
        Result<SaleViewModel> model;
        var entity = await _db.Sales.FirstOrDefaultAsync(x => x.SaleId == id);
        if (entity is null)
        {
            return Result<SaleViewModel>.NotFoundError("Sale not found");
        }

        if (sale.Amount > MaxSaleAmount)
        {
            return Result<SaleViewModel>.ValidationError(MaxSaleAmountError);
        }

        if (!await HasBusinessProductsAsync(sale.SaleDetails))
        {
            return Result<SaleViewModel>.ValidationError("One or more products do not exist in your business.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        entity.Date = sale.Date;
        entity.InvoiceNo = sale.InvoiceNo;
        entity.Amount = sale.Amount;
        await _db.SaveChangesAsync();

        await _db.SaleDetails
            .Where(x => x.SaleId == id)
            .ExecuteDeleteAsync();

        var details = sale.SaleDetails
            .Select(d => new SaleDetail
            {
                BusinessId = _db.CurrentBusinessId,
                SaleId = id,
                Lno = d.Lno,
                ProductId = d.ProductId,
                Quantity = d.Quantity,
                Price = d.Price
            })
            .ToList();
        await _db.SaleDetails.AddRangeAsync(details);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        sale.SaleId = id;
        model = Result<SaleViewModel>.Success("Sale updated successfully", sale);
        return model;
    }

    public async Task<Result<SaleViewModel>> DeleteSaleAsync(int id)
    {
        Result<SaleViewModel> model;
        await using var transaction = await _db.Database.BeginTransactionAsync();
        await _db.SaleDetails
            .Where(x => x.SaleId == id)
            .ExecuteDeleteAsync();
        var deleted = await _db.Sales
            .Where(x => x.SaleId == id)
            .ExecuteDeleteAsync();
        if (deleted == 0)
        {
            return Result<SaleViewModel>.NotFoundError("Sale not found");
        }

        await transaction.CommitAsync();
        model = Result<SaleViewModel>.Success();
        return model;
    }

    private async Task<bool> HasBusinessProductsAsync(IEnumerable<SaleDetailViewModel> details)
    {
        var productIds = details.Select(detail => detail.ProductId).Distinct().ToList();
        return await _db.Products.CountAsync(product => productIds.Contains(product.ProductId)) == productIds.Count;
    }
}
