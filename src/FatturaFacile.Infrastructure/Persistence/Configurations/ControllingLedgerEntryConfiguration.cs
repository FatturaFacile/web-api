// <copyright file="ControllingLedgerEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ControllingLedgerEntry"/> to the Laravel table "analytical_ledger_entries".</summary>
public sealed class ControllingLedgerEntryConfiguration : IEntityTypeConfiguration<ControllingLedgerEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ControllingLedgerEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("analytical_ledger_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PostingDate);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.FiscalMonth);
        _ = builder.Property(e => e.SourceType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.AccountCode).HasMaxLength(40);
        _ = builder.Property(e => e.NatureType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.JobId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.ProductFamilyId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.SalesAgentId);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 4);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.Description).HasMaxLength(255);
        _ = builder.Property(e => e.IsAllocated);
        _ = builder.Property(e => e.AllocationRunId);
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.FiscalMonth });
        _ = builder.HasIndex(e => e.CostCenterId);
        _ = builder.HasIndex(e => e.JobId);
        _ = builder.HasIndex(e => e.AllocationRunId);
    }
}
