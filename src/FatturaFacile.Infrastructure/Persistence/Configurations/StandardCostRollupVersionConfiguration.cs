// <copyright file="StandardCostRollupVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ManufacturingCosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="StandardCostRollupVersion"/>.</summary>
public sealed class StandardCostRollupVersionConfiguration : IEntityTypeConfiguration<StandardCostRollupVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StandardCostRollupVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("standard_cost_rollup_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.EffectiveFrom);
        _ = builder.Property(e => e.EffectiveTo);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ValuationStandard).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.CurrencyCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.RootItemIds);
        _ = builder.Property(e => e.ItemsCount);
        _ = builder.Property(e => e.NodesCount);
        _ = builder.Property(e => e.CalculatedAt);
        _ = builder.Property(e => e.FrozenAt);
        _ = builder.Property(e => e.FrozenBy);
        _ = builder.Property(e => e.TotalStandardValue).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear }).IsUnique().HasFilter("status = 'frozen_active' AND deleted_at IS NULL");
    }
}
