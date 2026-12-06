// <copyright file="PurchaseOrderItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PurchaseOrderItem"/> to "purchase_order_items". The product has no foreign key: the products table is
/// not part of this API yet.
/// </summary>
public sealed class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseOrderItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_order_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.PurchaseOrderId).IsRequired();
        _ = builder.Property(i => i.Position);
        _ = builder.Property(i => i.ProductId);
        _ = builder.Property(i => i.Description).HasMaxLength(PurchaseOrderItem.DescriptionMaxLength).IsRequired();
        _ = builder.Property(i => i.Quantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(i => i.TaxRate).HasPrecision(7, 2);
        _ = builder.Property(i => i.LineTotal).HasPrecision(18, 2);
        _ = builder.Property(i => i.QuantityReceived).HasPrecision(18, 4);
        _ = builder.Ignore(i => i.OpenQuantity);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(i => i.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.PurchaseOrderId);
    }
}
