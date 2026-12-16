// <copyright file="FxAccountingEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxAccountingEntry"/> to the Laravel table "fxh_accounting_entries".</summary>
public sealed class FxAccountingEntryConfiguration : IEntityTypeConfiguration<FxAccountingEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxAccountingEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_accounting_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContractId);
        _ = builder.Property(e => e.AllocationId);
        _ = builder.Property(e => e.ValuationId);
        _ = builder.Property(e => e.EventType).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.EntryDate);
        _ = builder.Property(e => e.Standard).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Lines).IsRequired();
        _ = builder.Property(e => e.TotalAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.PostedAt);
        _ = builder.HasOne<FxDerivativeContract>().WithMany().HasForeignKey(e => e.ContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContractId, e.Status });
    }
}
