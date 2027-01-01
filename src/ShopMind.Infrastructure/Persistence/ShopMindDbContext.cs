using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopMind.Core.Entities;

namespace ShopMind.Infrastructure.Persistence;

public sealed class ShopMindDbContext(DbContextOptions<ShopMindDbContext> options)
    : DbContext(options), IDataProtectionKeyContext
{
    public DbSet<AIModel> AIModels => Set<AIModel>();
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopMindDbContext).Assembly);
    }
}