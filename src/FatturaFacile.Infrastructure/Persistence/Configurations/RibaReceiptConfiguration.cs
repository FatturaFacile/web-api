// <copyright file="RibaReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RibaReceipt"/> to the Laravel table "riba_receipts".
/// </summary>
public sealed class RibaReceiptConfiguration : IEntityTypeConfiguration<RibaReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RibaReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("riba_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RibaPresentationId).IsRequired();
        _ = builder.Property(e => e.PaymentBatchId).IsRequired();
        _ = builder.Property(e => e.PaymentLineId).IsRequired();
        _ = builder.Property(e => e.InvoiceId).IsRequired();
        _ = builder.Property(e => e.PaymentId);
        _ = builder.Property(e => e.ReceiptNumber);
        _ = builder.Property(e => e.DueDate).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.DebtorName).HasMaxLength(RibaReceipt.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.DebtorTaxCode).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.DebtorAddress).HasMaxLength(RibaReceipt.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.DebtorPostalCode).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.DebtorCity).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.DebtorAbi).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.DebtorCab).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.UnpaidAt);
        _ = builder.Property(e => e.UnpaidReason).HasMaxLength(RibaReceipt.UnpaidReasonMaxLength);
        _ = builder.Property(e => e.UnpaidFee).HasPrecision(15, 2);
        _ = builder.Ignore(e => e.IsOpen);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RibaPresentation>().WithMany().HasForeignKey(e => e.RibaPresentationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.PaymentBatchId);
        _ = builder.HasIndex(e => e.PaymentLineId);
        _ = builder.HasIndex(e => e.InvoiceId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
