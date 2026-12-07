// <copyright file="BankStatementLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BankStatementLine"/> to "bank_statement_lines". The matched invoice is a plain identifier because the line
/// matches either a customer or a supplier invoice.
/// </summary>
public sealed class BankStatementLineConfiguration : IEntityTypeConfiguration<BankStatementLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BankStatementLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bank_statement_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.BankStatementId).IsRequired();
        _ = builder.Property(l => l.LineNumber);
        _ = builder.Property(l => l.BookingDate);
        _ = builder.Property(l => l.ValueDate);
        _ = builder.Property(l => l.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(l => l.Amount).HasPrecision(18, 2);
        _ = builder.Property(l => l.FeeAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(l => l.DedupeKey).HasMaxLength(BankStatement.HashLength).IsRequired();
        _ = builder.Property(l => l.Reference).HasMaxLength(BankStatementLine.ReferenceMaxLength);
        _ = builder.Property(l => l.QrReference).HasMaxLength(BankStatementLine.ReferenceMaxLength);
        _ = builder.Property(l => l.Description);
        _ = builder.Property(l => l.CounterpartName).HasMaxLength(BankStatementLine.ReferenceMaxLength);
        _ = builder.Property(l => l.CounterpartIban).HasMaxLength(BankAccount.IbanMaxLength);
        _ = builder.Property(l => l.EntryReference).HasMaxLength(BankStatementLine.ReferenceMaxLength);
        _ = builder.Property(l => l.Reconciled);
        _ = builder.Property(l => l.MatchedDocumentId);
        _ = builder.Property(l => l.ReconciliationType).HasMaxLength(30);
        _ = builder.Property(l => l.ReconciliationCategory).HasMaxLength(50);
        _ = builder.Property(l => l.LedgerAccountCode).HasMaxLength(BankingVocabulary.LedgerAccountCodeMaxLength);
        _ = builder.Property(l => l.ReconciliationNotes).HasMaxLength(BankStatementLine.NotesMaxLength);
        _ = builder.Property(l => l.JournalEntryId);
        _ = builder.Property(l => l.ReconciliationRuleId);
        _ = builder.Property(l => l.ReconciledAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.ExceptionCode).HasMaxLength(50);
        _ = builder.Property(l => l.ExceptionCandidateId);
        _ = builder.Ignore(l => l.GrossAmount);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankStatement>().WithMany().HasForeignKey(l => l.BankStatementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => l.BankStatementId);
        _ = builder.HasIndex(l => l.DedupeKey);
        _ = builder.HasIndex(l => l.Reconciled);
    }
}
