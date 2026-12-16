// <copyright file="StandardCostRollupNodeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ManufacturingCosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="StandardCostRollupNode"/>.</summary>
public sealed class StandardCostRollupNodeConfiguration : IEntityTypeConfiguration<StandardCostRollupNode>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StandardCostRollupNode> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("standard_cost_rollup_nodes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RollupVersionId);
        _ = builder.Property(e => e.RootItemId);
        _ = builder.Property(e => e.ParentNodeId);
        _ = builder.Property(e => e.NodeType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Level);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.BomId);
        _ = builder.Property(e => e.RoutingId);
        _ = builder.Property(e => e.SubcontractingPhaseId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.Label).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.QuantityPerParent).HasPrecision(18, 6);
        _ = builder.Property(e => e.ScrapFactor).HasPrecision(18, 6);
        _ = builder.Property(e => e.ComponentMaterialCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.DirectLaborCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.MachineRunAndSetupCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.SubcontractingCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.ManufacturingOverheadSurcharge).HasPrecision(18, 6);
        _ = builder.Property(e => e.CoProductByProductCredit).HasPrecision(18, 6);
        _ = builder.Property(e => e.TotalStandardUnitCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.ExtendedCost).HasPrecision(18, 6);
        _ = builder.HasIndex(e => new { e.TenantId, e.RollupVersionId, e.RootItemId, e.Sequence });
    }
}
