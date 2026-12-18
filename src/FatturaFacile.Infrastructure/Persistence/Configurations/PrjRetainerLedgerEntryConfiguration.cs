// <copyright file="PrjRetainerLedgerEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjRetainerLedgerEntry"/>.</summary>
public sealed class PrjRetainerLedgerEntryConfiguration : IEntityTypeConfiguration<PrjRetainerLedgerEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjRetainerLedgerEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_retainer_ledger_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.BillingContractId);
        _ = builder.Property(e => e.EntryType).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.SourceType).HasMaxLength(32);
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.EntryDate);
        _ = builder.Property(e => e.Hours).HasPrecision(18, 4);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 4);
        _ = builder.Property(e => e.BalanceHoursAfter).HasPrecision(18, 4);
        _ = builder.Property(e => e.BalanceAmountAfter).HasPrecision(18, 4);
        _ = builder.Property(e => e.Note).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.BillingContractId });
    }
}
