// <copyright file="ReconciliationMatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ReconciliationMatch"/> to the Laravel table "reconciliation_matches".
/// </summary>
public sealed class ReconciliationMatchConfiguration : IEntityTypeConfiguration<ReconciliationMatch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReconciliationMatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("reconciliation_matches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BankReconciliationId).IsRequired();
        _ = builder.Property(e => e.BankStatementLineId).IsRequired();
        _ = builder.Property(e => e.MatchedEntityType).HasMaxLength(ReconciliationMatch.EntityTypeMaxLength).IsRequired();
        _ = builder.Property(e => e.MatchedEntityId).IsRequired();
        _ = builder.Property(e => e.MatchType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AllocatedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ConfidenceScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.ReconciledBy);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankReconciliation>().WithMany().HasForeignKey(e => e.BankReconciliationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankStatementLine>().WithMany().HasForeignKey(e => e.BankStatementLineId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.BankReconciliationId);
        _ = builder.HasIndex(e => e.BankStatementLineId);
        _ = builder.HasIndex(e => e.MatchedEntityId);
    }
}
