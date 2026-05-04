using BOETIK.Data;
using BOETIK.Models;

namespace BOETIK.Services;

public class PurchaseService
{
    private readonly AppDbContext _context;
    private readonly StockService _stockService;

    public PurchaseService(
        AppDbContext context,
        StockService stockService)
    {
        _context = context;
        _stockService = stockService;
    }

    public async Task SavePurchaseAsync(Purchase purchase)
    {
        // Hitung total
        purchase.TotalAmount = purchase.Items.Sum(x => x.Subtotal);

        // Simpan purchase
        _context.Purchases.Add(purchase);
        await _context.SaveChangesAsync();

        // Update stock untuk setiap item
        foreach (var item in purchase.Items)
        {
            await _stockService.UpdateStockAsync(
                productId: item.ProductId,
                qty: item.Qty,
                movementType: "IN",
                referenceType: "PURCHASE",
                referenceId: purchase.Id
            );
        }
    }
}