using Microsoft.EntityFrameworkCore;
using BOETIK.Models;

namespace BOETIK.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<StockSummary>()
        .HasKey(x => x.ProductId);

    modelBuilder.Entity<StockSummary>()
        .HasOne(x => x.Product)
        .WithOne()
        .HasForeignKey<StockSummary>(x => x.ProductId);
}

    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<StockSummary> StockSummaries => Set<StockSummary>();
}