// <copyright file="PayrollLedgerPostingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PayrollLedgerPosting"/> to the Laravel table "payroll_ledger_postings".
/// </summary>
public sealed class PayrollLedgerPostingConfiguration : IEntityTypeConfiguration<PayrollLedgerPosting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollLedgerPosting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_ledger_postings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.PayrollRunId).IsRequired();
        _ = builder.Property(p => p.Status).HasMaxLength(PayrollPostingStatuses.MaxLength).IsRequired();
        _ = builder.Property(p => p.RunDate);
        _ = builder.Property(p => p.Currency).HasMaxLength(JournalLine.CurrencyLength).IsRequired();
        _ = builder.Property(p => p.Payload).IsRequired();
        _ = builder.Property(p => p.JournalEntryId);
        _ = builder.Property(p => p.LastError);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => p.PayrollRunId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
