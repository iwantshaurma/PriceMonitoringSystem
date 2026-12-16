
using Microsoft.EntityFrameworkCore;
using PriceMonitoringSystem.Models;

namespace PriceMonitoringSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Store> Stores => Set<Store>();

    public DbSet<ProductStoreLink> ProductStoreLinks =>
        Set<ProductStoreLink>();

    public DbSet<PriceRecord> PriceRecords => Set<PriceRecord>();

    public DbSet<CollectionLog> CollectionLogs =>
        Set<CollectionLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasMany(p => p.StoreLinks)
            .WithOne(l => l.Product)
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Store>()
            .HasMany(s => s.ProductLinks)
            .WithOne(l => l.Store)
            .HasForeignKey(l => l.StoreId);

        modelBuilder.Entity<ProductStoreLink>()
            .HasMany(l => l.PriceRecords)
            .WithOne(p => p.ProductStoreLink)
            .HasForeignKey(p => p.ProductStoreLinkId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductStoreLink>()
            .HasIndex(l => new { l.ProductId, l.StoreId })
            .IsUnique();

        modelBuilder.Entity<Store>().HasData(
            new Store
            {
                Id = 1,
                Name = "Водопарад",
                Domain = "vodoparad.ru"
            },
            new Store
            {
                Id = 2,
                Name = "РусКлимат",
                Domain = "rusklimat.ru"
            },
            new Store
            {
                Id = 3,
                Name = "Домотекс",
                Domain = "domotex.ru"
            },
            new Store
            {
                Id = 4,
                Name = "Смеситель96",
                Domain = "smesitel96.ru"
            },
            new Store
            {
                Id = 5,
                Name = "Сантехника-Онлайн",
                Domain = "santehnika-online.ru"
            },
            new Store
            {
                Id = 6,
                Name = "Гипермаркет Дом",
                Domain = "gipermarketdom.ru"
            }
        );
    }
}
