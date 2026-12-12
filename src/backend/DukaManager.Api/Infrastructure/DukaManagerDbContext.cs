using Microsoft.EntityFrameworkCore;

namespace DukaManager.Api.Infrastructure;

/// <summary>
/// Development database boundary. Domain entities and mappings are added
/// module-by-module after their invariants have been translated into tests.
/// </summary>
public sealed class DukaManagerDbContext(DbContextOptions<DukaManagerDbContext> options)
    : DbContext(options);
