// <copyright file="TaxF24DelegationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxF24Delegation"/> to the tpc_f24_delegations table.</summary>
public sealed class TaxF24DelegationConfiguration : IEntityTypeConfiguration<TaxF24Delegation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxF24Delegation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_f24_delegations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Reference).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ModelType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PaymentDueDate);
        _ = builder.Property(e => e.TaxpayerFiscalCode).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.VatNumber).HasMaxLength(20);
        _ = builder.Property(e => e.TaxpayerName).HasMaxLength(100);
        _ = builder.Property(e => e.SectionSubtotals);
        _ = builder.Property(e => e.CompileSources);
        _ = builder.Property(e => e.TotalDebit).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalCreditOffset).HasPrecision(15, 2);
        _ = builder.Property(e => e.FinalNetBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.TransmissionChannel).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PdfPath).HasMaxLength(255);
        _ = builder.Property(e => e.TelematicFileName).HasMaxLength(120);
        _ = builder.Property(e => e.TelematicFileContent);
        _ = builder.Property(e => e.TelematicFileHash).HasMaxLength(64);
        _ = builder.Property(e => e.ExportedAt);
        _ = builder.Property(e => e.QuietanzaPdfPath).HasMaxLength(255);
        _ = builder.Property(e => e.QuietanzaProtocolNumber).HasMaxLength(40);
        _ = builder.Property(e => e.QuietanzaPaidOn);
        _ = builder.Property(e => e.BankAccountId);
        _ = builder.Property(e => e.AccountingJournalEntryId);
        _ = builder.Property(e => e.PaymentJournalEntryId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Reference }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.PaymentDueDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
