// <copyright file="ProductionCostVarianceBreakdownConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ManufacturingCosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProductionCostVarianceBreakdown"/>.</summary>
public sealed class ProductionCostVarianceBreakdownConfiguration : IEntityTypeConfiguration<ProductionCostVarianceBreakdown>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProductionCostVarianceBreakdown> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("production_cost_variance_breakdowns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CostLedgerId);
        _ = builder.Property(e => e.ProductionOrderId);
        _ = builder.Property(e => e.MfgItemId);
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.Scope).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.LineReference).HasMaxLength(60);
        _ = builder.Property(e => e.Label).HasMaxLength(190);
        _ = builder.Property(e => e.DepartmentCode).HasMaxLength(40);
        _ = builder.Property(e => e.SettledOn);
        _ = builder.Property(e => e.StandardCostForOutput).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.MaterialUsageVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.MaterialPriceVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.ScrapYieldVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.LaborEfficiencyVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.LaborRateVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.MachineEfficiencyVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.MachineRateVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.SubcontractingVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.OverheadAbsorptionVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalVariance).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderId }).IsUnique().HasFilter("scope = 'order' AND deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Scope, e.SettledOn });
    }
}
