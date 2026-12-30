// <copyright file="EliminationJournalLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="EliminationJournalLine"/> to "cons_elimination_journal_lines".</summary>
public sealed class EliminationJournalLineConfiguration : IEntityTypeConfiguration<EliminationJournalLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EliminationJournalLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cons_elimination_journal_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PerimeterId);
        _ = builder.Property(e => e.JournalId);
        _ = builder.Property(e => e.LineNo);
        _ = builder.Property(e => e.NodeId);
        _ = builder.Property(e => e.CounterpartyNodeId);
        _ = builder.Property(e => e.IsVariance);
        _ = builder.Property(e => e.AccountCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AccountName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Formula).HasMaxLength(500);
        _ = builder.Property(e => e.SourceRef).HasMaxLength(120);
        _ = builder.Property(e => e.Debit).HasPrecision(18, 4);
        _ = builder.Property(e => e.Credit).HasPrecision(18, 4);
        _ = builder.Property(e => e.FxRate).HasPrecision(18, 8);
        _ = builder.HasOne<GroupPerimeter>().WithMany().HasForeignKey(e => e.PerimeterId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PerimeterId, e.JournalId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
