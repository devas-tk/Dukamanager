using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DukaManager.Api.Infrastructure;

/// <summary>
/// Supplies EF tooling with a context for creating development migrations.
/// A connection string must be supplied explicitly through the environment;
/// no production or committed credential is loaded by this factory.
/// </summary>
public sealed class DukaManagerDbContextFactory
    : IDesignTimeDbContextFactory<DukaManagerDbContext>
{
    public DukaManagerDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__PostgreSql");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set ConnectionStrings__PostgreSql to a local development database connection string before using EF Core migration tooling.");
        }

        var options = new DbContextOptionsBuilder<DukaManagerDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new DukaManagerDbContext(options);
    }
}
