// <copyright file="AnalyticalEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AnalyticalEntry"/> to the Laravel table "analytical_entries".</summary>
public sealed class AnalyticalEntryConfiguration : IEntityTypeConfiguration<AnalyticalEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AnalyticalEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("analytical_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntryType).HasMaxLength(28).IsRequired();
        _ = builder.Property(e => e.PostingDate);
        _ = builder.Property(e => e.PeriodKey).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(255);
        _ = builder.Property(e => e.SourceType).HasMaxLength(40);
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.GlJournalEntryId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.ApportionmentRunId);
        _ = builder.Property(e => e.IsReversed);
        _ = builder.Property(e => e.ReversedByEntryId);
        _ = builder.HasIndex(e => new { e.TenantId, e.PeriodKey, e.EntryType });
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceType, e.SourceId });
        _ = builder.HasIndex(e => e.ApportionmentRunId);
    }
}
