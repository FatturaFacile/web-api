// <copyright file="StandardCostItemBreakdownConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ManufacturingCosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="StandardCostItemBreakdown"/>.</summary>
public sealed class StandardCostItemBreakdownConfiguration : IEntityTypeConfiguration<StandardCostItemBreakdown>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StandardCostItemBreakdown> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("standard_cost_item_breakdowns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RollupVersionId);
        _ = builder.Property(e => e.MfgItemId);
        _ = builder.Property(e => e.ItemCode).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.ItemName).HasMaxLength(240).IsRequired();
        _ = builder.Property(e => e.BomId);
        _ = builder.Property(e => e.RoutingId);
        _ = builder.Property(e => e.LowLevel);
        _ = builder.Property(e => e.IsManufactured);
        _ = builder.Property(e => e.BaseQuantity).HasPrecision(18, 6);
        _ = builder.Property(e => e.ComponentMaterialCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.DirectLaborCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.MachineRunAndSetupCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.SubcontractingCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.ManufacturingOverheadSurcharge).HasPrecision(18, 6);
        _ = builder.Property(e => e.CoProductByProductCredit).HasPrecision(18, 6);
        _ = builder.Property(e => e.TotalStandardUnitCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.ExcludedNonProductionCost).HasPrecision(18, 6);
        _ = builder.HasIndex(e => new { e.TenantId, e.RollupVersionId, e.MfgItemId });
    }
}
