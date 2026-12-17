// <copyright file="ProductionOrderCostLedgerConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ManufacturingCosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProductionOrderCostLedger"/>.</summary>
public sealed class ProductionOrderCostLedgerConfiguration : IEntityTypeConfiguration<ProductionOrderCostLedger>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProductionOrderCostLedger> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("production_order_cost_ledgers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.ProductionOrderId);
        _ = builder.Property(e => e.OrderNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.ItemCode).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.ItemName).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.StandardCostRollupVersionId);
        _ = builder.Property(e => e.ValuationMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CurrencyCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.PlannedMaterialCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualMaterialCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.PlannedLaborCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualLaborCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.PlannedMachineCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualMachineCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.PlannedSubcontractingCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualSubcontractingCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.PlannedOverheadCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.AppliedOverheadCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.CoProductAllocatedCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.ByProductScrapCredit).HasPrecision(18, 4);
        _ = builder.Property(e => e.CurrentWipBalance).HasPrecision(18, 4);
        _ = builder.Property(e => e.SettledFinishedGoodsValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalVarianceAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.PlannedLaborMinutes).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualLaborMinutes).HasPrecision(18, 4);
        _ = builder.Property(e => e.PlannedMachineMinutes).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualMachineMinutes).HasPrecision(18, 4);
        _ = builder.Property(e => e.TargetQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.CompletedQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.ScrappedQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualUnitCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.StandardUnitCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.PostToGl);
        _ = builder.Property(e => e.SettledAt);
        _ = builder.Property(e => e.SettledBy);
        _ = builder.Property(e => e.SettlementJournalEntryId);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
