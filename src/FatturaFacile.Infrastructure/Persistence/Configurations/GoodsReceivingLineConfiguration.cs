// <copyright file="GoodsReceivingLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="GoodsReceivingLine"/> to "goods_receiving_lines".
/// </summary>
public sealed class GoodsReceivingLineConfiguration : IEntityTypeConfiguration<GoodsReceivingLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GoodsReceivingLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("goods_receiving_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.GoodsReceiptId).IsRequired();
        _ = builder.Property(l => l.PurchaseOrderLineId).IsRequired();
        _ = builder.Property(l => l.LineNumber);
        _ = builder.Property(l => l.ItemId);
        _ = builder.Property(l => l.OrderedQuantity).HasPrecision(14, 4);
        _ = builder.Property(l => l.PreviouslyReceivedQuantity).HasPrecision(14, 4);
        _ = builder.Property(l => l.ReceivedQuantity).HasPrecision(14, 4);
        _ = builder.Property(l => l.AcceptedQuantity).HasPrecision(14, 4);
        _ = builder.Property(l => l.QuarantinedQuantity).HasPrecision(14, 4);
        _ = builder.Property(l => l.RejectedQuantity).HasPrecision(14, 4);
        _ = builder.Property(l => l.UnitOfMeasure).HasMaxLength(GoodsReceivingLine.UomMaxLength);
        _ = builder.Property(l => l.ToleranceStatus).HasMaxLength(32).IsRequired();
        _ = builder.Property(l => l.VariancePct).HasPrecision(10, 4);
        _ = builder.Property(l => l.OverDeliveryPctApplied).HasPrecision(8, 2);
        _ = builder.Property(l => l.UnderDeliveryPctApplied).HasPrecision(8, 2);
        _ = builder.Property(l => l.EnforcementMode).HasMaxLength(32).IsRequired();
        _ = builder.Property(l => l.IsFinalDelivery);
        _ = builder.Property(l => l.RequiresQualityControl);
        _ = builder.Property(l => l.QualityStatus).HasMaxLength(24).IsRequired();
        _ = builder.Property(l => l.QualityInspectionId);
        _ = builder.Property(l => l.QualityReleasedQuantity).HasPrecision(14, 4);
        _ = builder.Property(l => l.QualityResolvedAt);
        _ = builder.Property(l => l.QualityResolvedBy);
        _ = builder.Property(l => l.QualityResolutionNotes);
        _ = builder.Property(l => l.PurchaseReceiptLineIds);
        _ = builder.Property(l => l.DestinationLocationId);
        _ = builder.Property(l => l.QuarantineLocationId);
        _ = builder.Property(l => l.Notes);
        _ = builder.Property(l => l.NcrId);
        _ = builder.Property(l => l.NcrNumber).HasMaxLength(GoodsReceivingLine.NcrTextMaxLength);
        _ = builder.Property(l => l.NcrSeverity).HasMaxLength(16);
        _ = builder.Property(l => l.NcrTitle).HasMaxLength(GoodsReceivingLine.NcrTextMaxLength);
        _ = builder.Property(l => l.NcrDescription).HasMaxLength(GoodsReceivingLine.NcrDescriptionMaxLength);
        _ = builder.Property(l => l.NcrQuantity).HasPrecision(14, 4);
        _ = builder.Property(l => l.NcrRaisedAt);
        _ = builder.Property(l => l.NcrRaisedBy);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<GoodsReceivingReceipt>().WithMany().HasForeignKey(l => l.GoodsReceiptId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrderLine>().WithMany().HasForeignKey(l => l.PurchaseOrderLineId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => new { l.TenantId, l.GoodsReceiptId });
        _ = builder.HasIndex(l => new { l.TenantId, l.PurchaseOrderLineId });
        _ = builder.HasIndex(l => new { l.TenantId, l.QualityStatus });
    }
}
