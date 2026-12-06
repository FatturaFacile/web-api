// <copyright file="PurchaseReturnConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the goods sent back to suppliers.
/// </summary>
public sealed class PurchaseReturnConfiguration : IEntityTypeConfiguration<PurchaseReturn>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseReturn> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_returns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.CompanyId);
        _ = builder.Property(r => r.PurchaseOrderId).IsRequired();
        _ = builder.Property(r => r.PurchaseReceiptId);
        _ = builder.Property(r => r.SupplierId).IsRequired();
        _ = builder.Property(r => r.ReturnNumber).HasMaxLength(255).IsRequired();
        _ = builder.Property(r => r.ReturnDate);
        _ = builder.Property(r => r.ReturnedByUserId).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.TotalAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.Reason).HasMaxLength(PurchaseReturn.ReasonMaxLength);
        _ = builder.Property(r => r.Notes);
        _ = builder.Property(r => r.CreditNoteRequestedAt);
        _ = builder.Property(r => r.CreditNoteReference).HasMaxLength(255);
        _ = builder.Property(r => r.CreditNotePassiveInvoiceId);
        _ = builder.Property(r => r.JournalEntryId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(r => r.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(r => r.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<PurchaseReceipt>().WithMany().HasForeignKey(r => r.PurchaseReceiptId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Supplier>().WithMany().HasForeignKey(r => r.SupplierId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(r => r.Status);
        _ = builder.HasIndex(r => r.CompanyId);
    }
}
