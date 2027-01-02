// <copyright file="SupplierInvoiceSubmissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierInvoiceSubmission"/> to "sp_invoice_submissions".</summary>
public sealed class SupplierInvoiceSubmissionConfiguration : IEntityTypeConfiguration<SupplierInvoiceSubmission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierInvoiceSubmission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_invoice_submissions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.PassiveInvoiceId);
        _ = builder.Property(e => e.PurchaseOrderId);
        _ = builder.Property(e => e.AsnId);
        _ = builder.Property(e => e.Format).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.StoragePath).HasMaxLength(500).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasIndex(e => e.PassiveInvoiceId).IsUnique();
        _ = builder.HasOne<PassiveInvoice>().WithMany().HasForeignKey(e => e.PassiveInvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
