using BOETIK.Data;
using BOETIK.Models;
using Microsoft.EntityFrameworkCore;

namespace BOETIK.Services;

public class StockService
{
    private readonly AppDbContext _context;

    public StockService(AppDbContext context)
    {
        _context = context;
    }

    public async Task UpdateStockAsync(
        int productId,
        decimal qty,
        string movementType,
        string referenceType,
        int? referenceId = null,
        string? notes = null)
    {
        // Save stock movement
        var movement = new StockMovement
        {
            ProductId = productId,
            Qty = qty,
            MovementType = movementType,
            ReferenceType = referenceType,
            ReferenceId = referenceId,
            Notes = notes,
            MovementDate = DateTime.Now
        };

        _context.StockMovements.Add(movement);

        // Update stock summary
        var stock = await _context.StockSummaries
            .FirstOrDefaultAsync(x => x.ProductId == productId);

        if (stock == null)
        {
            stock = new StockSummary
            {
                ProductId = productId,
                CurrentStock = 0
            };

            _context.StockSummaries.Add(stock);
        }

        if (movementType == "IN")
            stock.CurrentStock += qty;

        else if (movementType == "OUT")
            stock.CurrentStock -= qty;

        else if (movementType == "ADJUST")
            stock.CurrentStock += qty;

        stock.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
    }
}