using DukaManager.Api.Domain.Businesses;
using DukaManager.Api.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace DukaManager.Api.Infrastructure;

public sealed class DukaManagerDbContext(DbContextOptions<DukaManagerDbContext> options)
    : DbContext(options)
{
    public DbSet<Business> Businesses => Set<Business>();
    public DbSet<ShopLocation> ShopLocations => Set<ShopLocation>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<UnitOfMeasure> UnitsOfMeasure => Set<UnitOfMeasure>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DukaManagerDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
