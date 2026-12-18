// <copyright file="PrjCostLedgerEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjCostLedgerEntry"/>.</summary>
public sealed class PrjCostLedgerEntryConfiguration : IEntityTypeConfiguration<PrjCostLedgerEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjCostLedgerEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_cost_ledger_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.WbsNodeId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.SourceType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SourceDocumentId).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.SourceDocumentReference).HasMaxLength(100);
        _ = builder.Property(e => e.CommittedAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.CurrencyCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ExchangeRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.BaseCurrencyCommittedAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.BaseCurrencyActualAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.PostingDate);
        _ = builder.Property(e => e.IsReconciled);
        _ = builder.Property(e => e.ReconciliationRef).HasMaxLength(100);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.SourceType, e.SourceDocumentId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.ProjectId, e.PostingDate });
    }
}
