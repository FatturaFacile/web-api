// <copyright file="CustomsLedgerPostingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsLedgerPosting"/> to the customs_ledger_postings table.</summary>
public sealed class CustomsLedgerPostingConfiguration : IEntityTypeConfiguration<CustomsLedgerPosting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsLedgerPosting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_ledger_postings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssessmentDecisionId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.PostingDate);
        _ = builder.Property(e => e.DutyAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.VatAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.FailureReason);
        _ = builder.HasOne<CustomsAssessmentDecision>().WithMany().HasForeignKey(e => e.AssessmentDecisionId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.AssessmentDecisionId).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
