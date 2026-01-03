using AutoPartsWarehouse.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsWarehouse.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Delivery> Deliveries { get; set; }
    public DbSet<SupplyItem> SupplyItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Настройка связи Поставщик -> Поставки
        modelBuilder.Entity<Delivery>()
            .HasOne(d => d.Supplier)
            .WithMany(s => s.Deliveries)
            .HasForeignKey(d => d.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);

        // Настройка связи Поставка -> Позиции
        modelBuilder.Entity<SupplyItem>()
            .HasOne(i => i.Delivery)
            .WithMany(d => d.SupplyItems)
            .HasForeignKey(i => i.DeliveryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}