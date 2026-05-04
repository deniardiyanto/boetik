namespace BOETIK.Models;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Unit { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
   
}