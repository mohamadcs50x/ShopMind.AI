using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopMind.Core.Entities;

namespace ShopMind.Infrastructure.Persistence.Configurations;

public sealed class AIModelConfiguration : IEntityTypeConfiguration<AIModel>
{
    public void Configure(EntityTypeBuilder<AIModel> builder)
    {
        builder.ToTable("ai_models");

        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Name).IsUnique();

        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Provider).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Endpoint).HasMaxLength(500).IsRequired();
        builder.Property(x => x.ModelId).HasMaxLength(150).IsRequired();
        builder.Property(x => x.EncryptedApiKey).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(500);
    }
}