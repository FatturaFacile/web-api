// <copyright file="GoodsReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="GoodsReceipt"/> to "goods_receipts". A purchase order that is deleted leaves the receipt standing (the
/// link is cleared).
/// </summary>
public sealed class GoodsReceiptConfiguration : IEntityTypeConfiguration<GoodsReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GoodsReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("goods_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.SupplierId).IsRequired();
        _ = builder.Property(r => r.PurchaseOrderId);
        _ = builder.Property(r => r.ReceiptNumber).HasMaxLength(GoodsReceipt.NumberMaxLength).IsRequired();
        _ = builder.Property(r => r.Date);
        _ = builder.Property(r => r.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(r => r.SupplierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(r => r.PurchaseOrderId).OnDelete(DeleteBehavior.SetNull);

        _ = builder.HasIndex(r => r.PurchaseOrderId);
        _ = builder.HasIndex(r => r.ReceiptNumber);
        _ = builder.HasIndex(r => new { r.TenantId, r.Date });
    }
}
