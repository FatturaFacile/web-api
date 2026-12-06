// <copyright file="YearEndClosingStageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="YearEndClosingStage"/> to "year_end_closing_stages". The summary is stored as JSON text.
/// </summary>
public sealed class YearEndClosingStageConfiguration : IEntityTypeConfiguration<YearEndClosingStage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<YearEndClosingStage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("year_end_closing_stages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.FiscalYearId);
        _ = builder.Property(s => s.LedgerType).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.Stage);
        _ = builder.Property(s => s.StageKey).HasMaxLength(30).IsRequired();
        _ = builder.Property(s => s.JournalEntryId);
        _ = builder.Property(s => s.SummaryJson).HasColumnName("summary");
        _ = builder.Property(s => s.ExecutedBy);
        _ = builder.Property(s => s.ExecutedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FiscalYear>().WithMany().HasForeignKey(s => s.FiscalYearId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.FiscalYearId, s.LedgerType, s.Stage });
    }
}
