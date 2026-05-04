namespace BOETIK.Models;

public class PurchaseItem
{
    public int Id { get; set; }

    public int PurchaseId { get; set; }

    public Purchase? Purchase { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public decimal Qty { get; set; }

    public decimal Price { get; set; }

    public decimal Subtotal => Qty * Price;
}