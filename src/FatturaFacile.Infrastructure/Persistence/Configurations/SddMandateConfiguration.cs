// <copyright file="SddMandateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SddMandate"/> to the "sdd_mandates" table.</summary>
public sealed class SddMandateConfiguration : IEntityTypeConfiguration<SddMandate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SddMandate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sdd_mandates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.BankAccountId);
        _ = builder.Property(e => e.MandateReference).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.Scheme).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.SequenceMode).HasMaxLength(9).IsRequired();
        _ = builder.Property(e => e.IsFinal);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.SignatureDate);
        _ = builder.Property(e => e.ValidUntil);
        _ = builder.Property(e => e.DebtorName).HasMaxLength(70).IsRequired();
        _ = builder.Property(e => e.DebtorIban).HasMaxLength(34).IsRequired();
        _ = builder.Property(e => e.DebtorBic).HasMaxLength(11);
        _ = builder.Property(e => e.CreditorIdentifier).HasMaxLength(35);
        _ = builder.Property(e => e.NoticeDays);
        _ = builder.Property(e => e.CollectionsCount);
        _ = builder.Property(e => e.FirstSubmittedAt);
        _ = builder.Property(e => e.LastCollectionDate);
        _ = builder.Property(e => e.PreviousMandateReference).HasMaxLength(35);
        _ = builder.Property(e => e.PreviousDebtorIban).HasMaxLength(34);
        _ = builder.Property(e => e.AmendmentCount);
        _ = builder.Property(e => e.SedaStatus).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.DocumentName).HasMaxLength(160);
        _ = builder.Property(e => e.DocumentPath).HasMaxLength(255);
        _ = builder.Property(e => e.SuspendedAt);
        _ = builder.Property(e => e.RevokedAt);
        _ = builder.Property(e => e.RevocationReason).HasMaxLength(255);
        _ = builder.Ignore(e => e.IsInForce);
        _ = builder.Ignore(e => e.NextSequenceType);
        _ = builder.HasIndex(e => e.Status);
        _ = builder.HasIndex(e => e.CustomerId);
        _ = builder.HasIndex(e => new { e.TenantId, e.MandateReference }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
