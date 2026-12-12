// <copyright file="ProtestDossierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ProtestDossier"/> to the Laravel table "protest_dossiers".
/// </summary>
public sealed class ProtestDossierConfiguration : IEntityTypeConfiguration<ProtestDossier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProtestDossier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("protest_dossiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CaseNumber).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PortfolioEffectId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.Kind).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.ReasonCode).HasMaxLength(30);
        _ = builder.Property(e => e.Reason);
        _ = builder.Property(e => e.EventDate);
        _ = builder.Property(e => e.NotaryName).HasMaxLength(140);
        _ = builder.Property(e => e.NominalAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.BankFeesAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.ProtestFeesAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.DefaultInterestAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.TotalRechargedAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.FeesVatExempt);
        _ = builder.Property(e => e.CreditBlockApplied);
        _ = builder.Property(e => e.RecoveryStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.ReopenedInstallmentIds);
        _ = builder.Property(e => e.PenaltyDebitNoteId);
        _ = builder.Property(e => e.PreviousStatus).HasMaxLength(30);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<PortfolioEffect>().WithMany().HasForeignKey(e => e.PortfolioEffectId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.CaseNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.PortfolioEffectId });
    }
}
