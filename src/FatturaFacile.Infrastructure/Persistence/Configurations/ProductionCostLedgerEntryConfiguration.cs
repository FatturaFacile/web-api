// <copyright file="ProductionCostLedgerEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ManufacturingCosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProductionCostLedgerEntry"/>.</summary>
public sealed class ProductionCostLedgerEntryConfiguration : IEntityTypeConfiguration<ProductionCostLedgerEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProductionCostLedgerEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("production_cost_ledger_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CostLedgerId);
        _ = builder.Property(e => e.ProductionOrderId);
        _ = builder.Property(e => e.EntryType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PostingDate);
        _ = builder.Property(e => e.SourceType).HasMaxLength(60);
        _ = builder.Property(e => e.SourceId).HasMaxLength(64);
        _ = builder.Property(e => e.MfgItemId);
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.StandardAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.WipDelta).HasPrecision(18, 4);
        _ = builder.Property(e => e.WipBalanceAfter).HasPrecision(18, 4);
        _ = builder.Property(e => e.StandardRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.ActualRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.Description).HasMaxLength(240);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderId });
    }
}
