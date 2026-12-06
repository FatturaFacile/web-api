// <copyright file="PurchaseReceiptLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the lines of the goods receipt notes.
/// </summary>
public sealed class PurchaseReceiptLineConfiguration : IEntityTypeConfiguration<PurchaseReceiptLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseReceiptLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_receipt_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.PurchaseReceiptId).IsRequired();
        _ = builder.Property(l => l.PurchaseOrderLineId).IsRequired();
        _ = builder.Property(l => l.QuantityReceived).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityAccepted).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityRejected).HasPrecision(18, 4);
        _ = builder.Property(l => l.LotNumber).HasMaxLength(PurchaseReceiptLine.IdentifierMaxLength);
        _ = builder.Property(l => l.SerialNumber).HasMaxLength(PurchaseReceiptLine.IdentifierMaxLength);
        _ = builder.Property(l => l.SerialNumbers);
        _ = builder.Property(l => l.WarehouseLocationId);
        _ = builder.Property(l => l.WarehouseBinId);
        _ = builder.Property(l => l.RejectionReason).HasMaxLength(PurchaseReceiptLine.ReasonMaxLength);
        _ = builder.Property(l => l.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(l => l.InspectionStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(l => l.QuantityReleased).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityReturned).HasPrecision(18, 4);
        _ = builder.Property(l => l.LandedCostAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.InspectionNotes);
        _ = builder.Ignore(l => l.Returnable);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseReceipt>().WithMany().HasForeignKey(l => l.PurchaseReceiptId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrderLine>().WithMany().HasForeignKey(l => l.PurchaseOrderLineId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => l.PurchaseReceiptId);
        _ = builder.HasIndex(l => l.PurchaseOrderLineId);
    }
}
