// <copyright file="JournalEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="JournalEntry"/> to the Laravel table "journal_entries". The batch, the workflow instance and the fiduciary
/// verifier belong to slices that are not ported, so they are plain columns without foreign key.
/// </summary>
public sealed class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("journal_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.BatchId);
        _ = builder.Property(e => e.BranchId);
        _ = builder.HasIndex(e => e.BranchId);
        _ = builder.Property(e => e.FiscalPeriodId).IsRequired();
        _ = builder.Property(e => e.FiscalYearId);
        _ = builder.Property(e => e.EntryNumber).HasMaxLength(JournalTypes.EntryNumberMaxLength).IsRequired();
        _ = builder.Property(e => e.JournalNumber);
        _ = builder.Property(e => e.PostingDate);
        _ = builder.Property(e => e.DocumentDate);
        _ = builder.Property(e => e.LedgerType).HasMaxLength(JournalTypes.ClassifierMaxLength).IsRequired();
        _ = builder.Property(e => e.JournalType).HasMaxLength(JournalTypes.ClassifierMaxLength).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(JournalTypes.DescriptionMaxLength).IsRequired();
        _ = builder.Property(e => e.SourceDocumentType).HasMaxLength(JournalTypes.SourceTypeMaxLength);
        _ = builder.Property(e => e.SourceDocumentId);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(JournalTypes.EntryNumberMaxLength);
        _ = builder.Property(e => e.WorkflowInstanceId);
        _ = builder.Property(e => e.RecurringJournalId);
        _ = builder.Property(e => e.Status).HasMaxLength(JournalStatuses.MaxLength).IsRequired();
        _ = builder.Property(e => e.TotalAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.PostedAt);
        _ = builder.Property(e => e.PostedBy);
        _ = builder.Property(e => e.AutoReverseOn);
        _ = builder.Property(e => e.ReversalDate);
        _ = builder.Property(e => e.ReversalJournalEntryId);
        _ = builder.Property(e => e.ReversedAt);
        _ = builder.Property(e => e.ReversedBy);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.SubmittedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectedBy);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(JournalTypes.DescriptionMaxLength);
        _ = builder.Property(e => e.FiduciaryVerified);
        _ = builder.Property(e => e.FiduciaryVerifiedAt);
        _ = builder.Property(e => e.FiduciaryVerifiedBy);
        _ = builder.Property(e => e.FiduciaryVerificationNote);
        _ = builder.Ignore(e => e.IsPosted);
        _ = builder.Ignore(e => e.IsDraft);
        _ = builder.Ignore(e => e.IsPendingApproval);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FiscalPeriod>().WithMany().HasForeignKey(e => e.FiscalPeriodId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalPeriodId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYearId, e.JournalNumber }).IsUnique().HasFilter("journal_number IS NOT NULL AND deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceDocumentType, e.SourceDocumentId });
        _ = builder.HasIndex(e => new { e.TenantId, e.PostingDate });
        _ = builder.HasIndex(e => e.CompanyId);
        _ = builder.HasIndex(e => e.BatchId);
        _ = builder.HasIndex(e => e.RecurringJournalId);
    }
}
