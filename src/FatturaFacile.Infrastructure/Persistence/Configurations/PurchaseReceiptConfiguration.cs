// <copyright file="PurchaseReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the goods receipt notes of the procurement module (the purchasing API keeps its own in goods_receipts).
/// </summary>
public sealed class PurchaseReceiptConfiguration : IEntityTypeConfiguration<PurchaseReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.CompanyId);
        _ = builder.Property(r => r.PurchaseOrderId).IsRequired();
        _ = builder.Property(r => r.ReceiptNumber).HasMaxLength(255).IsRequired();
        _ = builder.Property(r => r.SupplierDeliveryNoteRef).HasMaxLength(PurchaseReceipt.DeliveryNoteMaxLength);
        _ = builder.Property(r => r.ReceivedDate);
        _ = builder.Property(r => r.ReceivedByUserId).IsRequired();
        _ = builder.Property(r => r.WarehouseId);
        _ = builder.Property(r => r.InspectionStatus).HasMaxLength(30);
        _ = builder.Property(r => r.Notes);
        _ = builder.Property(r => r.InspectionRequired);
        _ = builder.Property(r => r.InspectedAt);
        _ = builder.Property(r => r.InspectedBy);
        _ = builder.Property(r => r.LandedCostAmount).HasPrecision(18, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(r => r.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(r => r.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(r => r.PurchaseOrderId);
        _ = builder.HasIndex(r => r.CompanyId);
    }
}
