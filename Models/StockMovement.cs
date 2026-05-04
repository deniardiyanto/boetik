namespace BOETIK.Models;

public class StockMovement
{
    public int Id { get; set; }

    public DateTime MovementDate { get; set; } = DateTime.Now;

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public string MovementType { get; set; } = "IN";
    // IN / OUT / ADJUST

    public decimal Qty { get; set; }

    public int? ReferenceId { get; set; }

    public string? ReferenceType { get; set; }
    // PURCHASE / SALE / DAMAGE / MANUAL

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}