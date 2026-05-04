using BOETIK.Data;
using BOETIK.Models;

namespace BOETIK.Services;

public class SalesService
{
    private readonly AppDbContext _context;
    private readonly StockService _stockService;

    public SalesService(
        AppDbContext context,
        StockService stockService)
    {
        _context = context;
        _stockService = stockService;
    }

    public async Task SaveSaleAsync(Sale sale)
    {
        // Hitung total penjualan
        sale.TotalAmount = sale.Items.Sum(x => x.Subtotal);

        // Simpan sale
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        // Kurangi stok
        foreach (var item in sale.Items)
        {
            await _stockService.UpdateStockAsync(
                productId: item.ProductId,
                qty: item.Qty,
                movementType: "OUT",
                referenceType: "SALE",
                referenceId: sale.Id
            );
        }
    }
}