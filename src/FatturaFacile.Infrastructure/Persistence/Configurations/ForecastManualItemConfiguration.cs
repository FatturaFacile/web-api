// <copyright file="ForecastManualItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LiquidityPlanning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ForecastManualItem"/> to the Laravel table "lp_manual_items".</summary>
public sealed class ForecastManualItemConfiguration : IEntityTypeConfiguration<ForecastManualItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ForecastManualItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lp_manual_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Label).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Tier).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.FirstDate);
        _ = builder.Property(e => e.Frequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.FirstDate });
    }
}
