// <copyright file="GoodsReceivingReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="GoodsReceivingReceipt"/> to "goods_receiving_receipts" (the legacy "goods_receipts" table belongs to the
/// purchasing API).
/// </summary>
public sealed class GoodsReceivingReceiptConfiguration : IEntityTypeConfiguration<GoodsReceivingReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GoodsReceivingReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("goods_receiving_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.ReceiptNumber).HasMaxLength(GoodsReceivingReceipt.NumberMaxLength).IsRequired();
        _ = builder.Property(r => r.PurchaseOrderId).IsRequired();
        _ = builder.Property(r => r.SupplierId).IsRequired();
        _ = builder.Property(r => r.WarehouseId);
        _ = builder.Property(r => r.SupplierDdtNumber).HasMaxLength(GoodsReceivingReceipt.DdtNumberMaxLength).IsRequired();
        _ = builder.Property(r => r.SupplierDdtDate);
        _ = builder.Property(r => r.PhysicalArrivalDate);
        _ = builder.Property(r => r.CarrierName).HasMaxLength(GoodsReceivingReceipt.CarrierMaxLength);
        _ = builder.Property(r => r.TrackingNumber).HasMaxLength(GoodsReceivingReceipt.TrackingMaxLength);
        _ = builder.Property(r => r.PackageCount);
        _ = builder.Property(r => r.PackageCondition).HasMaxLength(24).IsRequired();
        _ = builder.Property(r => r.PackageConditionNotes);
        _ = builder.Property(r => r.Status).HasMaxLength(32).IsRequired();
        _ = builder.Property(r => r.ToleranceDecision).HasMaxLength(12);
        _ = builder.Property(r => r.ToleranceApprovedBy);
        _ = builder.Property(r => r.ToleranceApprovedAt);
        _ = builder.Property(r => r.ToleranceApprovalNotes);
        _ = builder.Property(r => r.ToleranceRejectedBy);
        _ = builder.Property(r => r.ToleranceRejectedAt);
        _ = builder.Property(r => r.ToleranceRejectionNotes);
        _ = builder.Property(r => r.ToleranceWarnings);
        _ = builder.Property(r => r.InternalVoucherGeneratedAt);
        _ = builder.Property(r => r.PostedAt);
        _ = builder.Property(r => r.PostedBy);
        _ = builder.Property(r => r.PurchaseReceiptIds);
        _ = builder.Property(r => r.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(r => r.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(r => new { r.TenantId, r.ReceiptNumber });
        _ = builder.HasIndex(r => new { r.TenantId, r.Status });
        _ = builder.HasIndex(r => new { r.TenantId, r.PurchaseOrderId });
        _ = builder.HasIndex(r => new { r.TenantId, r.SupplierDdtNumber });
        _ = builder.HasIndex(r => new { r.TenantId, r.PhysicalArrivalDate });
    }
}
