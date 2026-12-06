// <copyright file="PurchaseOrderConfirmationLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the lines of the supplier order confirmations.
/// </summary>
public sealed class PurchaseOrderConfirmationLineConfiguration : IEntityTypeConfiguration<PurchaseOrderConfirmationLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseOrderConfirmationLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_order_confirmation_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.PurchaseOrderConfirmationId).IsRequired();
        _ = builder.Property(l => l.PurchaseOrderLineId).IsRequired();
        _ = builder.Property(l => l.OrderedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.ConfirmedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.OrderedUnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.ConfirmedUnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.RequestedDeliveryDate);
        _ = builder.Property(l => l.ConfirmedDeliveryDate);
        _ = builder.Property(l => l.QuantityVariance).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityVarianceBase).HasPrecision(18, 4);
        _ = builder.Property(l => l.PriceVariance).HasPrecision(18, 4);
        _ = builder.Property(l => l.PriceVariancePercent).HasPrecision(18, 4);
        _ = builder.Property(l => l.LineTotalVariance).HasPrecision(18, 2);
        _ = builder.Property(l => l.DeliveryDelayDays);
        _ = builder.Property(l => l.VarianceReason).HasMaxLength(PurchaseOrderConfirmationLine.ReasonMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrderConfirmation>().WithMany().HasForeignKey(l => l.PurchaseOrderConfirmationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrderLine>().WithMany().HasForeignKey(l => l.PurchaseOrderLineId).OnDelete(DeleteBehavior.Cascade);
    }
}
