// <copyright file="SbcFrameworkOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcFrameworkOrder"/> to "sbc_framework_orders". The tenant cascades on delete.
/// </summary>
public sealed class SbcFrameworkOrderConfiguration : IEntityTypeConfiguration<SbcFrameworkOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcFrameworkOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_framework_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.FrameworkOrderId).HasColumnName("framework_order_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.QuoteId).HasColumnName("quote_id");
        _ = builder.Property(e => e.OrderNumber).HasColumnName("order_number").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.OrderKind).HasColumnName("order_kind").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.CeilingAmount).HasColumnName("ceiling_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.ReleasedAmount).HasColumnName("released_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.RemainingCeiling).HasColumnName("remaining_ceiling").HasPrecision(18, 2);
        _ = builder.Property(e => e.ValidFrom).HasColumnName("valid_from");
        _ = builder.Property(e => e.ValidTo).HasColumnName("valid_to");
        _ = builder.Property(e => e.AtpQty).HasColumnName("atp_qty").HasPrecision(18, 3);
        _ = builder.Property(e => e.CtpQty).HasColumnName("ctp_qty").HasPrecision(18, 3);
        _ = builder.Property(e => e.RequestedQty).HasColumnName("requested_qty").HasPrecision(18, 3);
        _ = builder.Property(e => e.ReservedStockQty).HasColumnName("reserved_stock_qty").HasPrecision(18, 3);
        _ = builder.Property(e => e.ShippedQty).HasColumnName("shipped_qty").HasPrecision(18, 3);
        _ = builder.Property(e => e.BackorderQty).HasColumnName("backorder_qty").HasPrecision(18, 3);
        _ = builder.Property(e => e.TotalAmount).HasColumnName("total_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.FulfillmentStatus).HasColumnName("fulfillment_status").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Lines).HasColumnName("lines");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
