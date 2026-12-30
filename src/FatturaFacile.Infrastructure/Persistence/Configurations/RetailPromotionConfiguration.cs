// <copyright file="RetailPromotionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="RetailPromotion"/>. A deleted code can be used again.</summary>
public sealed class RetailPromotionConfiguration : IEntityTypeConfiguration<RetailPromotion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RetailPromotion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("retail_promotions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Value).HasPrecision(12, 4);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.BuyQuantity);
        _ = builder.Property(e => e.GetQuantity);
        _ = builder.Property(e => e.MinSubtotal).HasPrecision(12, 2);
        _ = builder.Property(e => e.StartsAt);
        _ = builder.Property(e => e.EndsAt);
        _ = builder.Property(e => e.Weekdays).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TimeFrom).HasMaxLength(5);
        _ = builder.Property(e => e.TimeTo).HasMaxLength(5);
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.IsStackable);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
