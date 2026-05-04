namespace BOETIK.Models;

public class Purchase
{
    public int Id { get; set; }

    public DateTime PurchaseDate { get; set; } = DateTime.Now;

    public int SupplierId { get; set; }

    public Supplier? Supplier { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<PurchaseItem> Items { get; set; } = new();
}