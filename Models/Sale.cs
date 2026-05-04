namespace BOETIK.Models;

public class Sale
{
    public int Id { get; set; }

    public DateTime SaleDate { get; set; } = DateTime.Now;

    public string? CustomerName { get; set; }

    public string SaleType { get; set; } = "DAILY_RECAP";
    // DAILY_RECAP / BIG_CUSTOMER

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<SaleItem> Items { get; set; } = new();
}