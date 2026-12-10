// <copyright file="PromotionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Promotion"/> to "promotions"; the rules are stored as JSON text.
/// </summary>
public sealed class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("promotions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.Code).HasMaxLength(Promotion.CodeMaxLength).IsRequired();
        _ = builder.Property(p => p.Name).HasMaxLength(Promotion.NameMaxLength).IsRequired();
        _ = builder.Property(p => p.Type).HasMaxLength(30).IsRequired();
        _ = builder.Property(p => p.Rules).IsRequired();
        _ = builder.Property(p => p.ValidFrom);
        _ = builder.Property(p => p.ValidTo);
        _ = builder.Property(p => p.IsStackable);
        _ = builder.Property(p => p.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.TenantId, p.Code });
    }
}
