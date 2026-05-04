namespace BOETIK.Models;

public class StockSummary
{
    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public decimal CurrentStock { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}