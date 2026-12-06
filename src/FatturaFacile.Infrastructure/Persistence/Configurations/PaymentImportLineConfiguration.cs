// <copyright file="PaymentImportLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PaymentImportLine"/> to "payment_import_lines". The invoice and the payment links are cleared when those
/// rows are deleted.
/// </summary>
public sealed class PaymentImportLineConfiguration : IEntityTypeConfiguration<PaymentImportLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentImportLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_import_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.PaymentImportId).IsRequired();
        _ = builder.Property(l => l.InvoiceId);
        _ = builder.Property(l => l.PaymentId);
        _ = builder.Property(l => l.EntryHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(l => l.BookingDate);
        _ = builder.Property(l => l.Amount).HasPrecision(18, 2);
        _ = builder.Property(l => l.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(l => l.Reference).HasMaxLength(255);
        _ = builder.Property(l => l.RemittanceInfo).HasMaxLength(500);
        _ = builder.Property(l => l.DebtorName).HasMaxLength(255);
        _ = builder.Property(l => l.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(l => l.Note);
        _ = builder.Property(l => l.FeeAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.ReferenceType).HasMaxLength(20);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PaymentImport>().WithMany().HasForeignKey(l => l.PaymentImportId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(l => l.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<InvoicePayment>().WithMany().HasForeignKey(l => l.PaymentId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(l => l.PaymentImportId);
        _ = builder.HasIndex(l => l.EntryHash);
    }
}
