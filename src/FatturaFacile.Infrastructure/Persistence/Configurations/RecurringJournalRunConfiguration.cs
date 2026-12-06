// <copyright file="RecurringJournalRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RecurringJournalRun"/> to the Laravel table "gl_recurring_journal_runs".
/// </summary>
public sealed class RecurringJournalRunConfiguration : IEntityTypeConfiguration<RecurringJournalRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RecurringJournalRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_recurring_journal_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.RecurringJournalId).IsRequired();
        _ = builder.Property(r => r.RunDate);
        _ = builder.Property(r => r.JournalEntryId).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RecurringJournal>().WithMany().HasForeignKey(r => r.RecurringJournalId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<JournalEntry>().WithMany().HasForeignKey(r => r.JournalEntryId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(r => new { r.RecurringJournalId, r.RunDate });
    }
}
