// <copyright file="GoodsReceiptItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="GoodsReceiptItem"/> to "goods_receipt_items". The product has no foreign key (the products table is not
/// part of this API yet); an order line that is deleted leaves the receipt line standing.
/// </summary>
public sealed class GoodsReceiptItemConfiguration : IEntityTypeConfiguration<GoodsReceiptItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GoodsReceiptItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("goods_receipt_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.GoodsReceiptId).IsRequired();
        _ = builder.Property(i => i.PurchaseOrderItemId);
        _ = builder.Property(i => i.ProductId);
        _ = builder.Property(i => i.Description).HasMaxLength(PurchaseOrderItem.DescriptionMaxLength).IsRequired();
        _ = builder.Property(i => i.Quantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.UnitCost).HasPrecision(18, 4);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<GoodsReceipt>().WithMany().HasForeignKey(i => i.GoodsReceiptId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrderItem>().WithMany().HasForeignKey(i => i.PurchaseOrderItemId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(i => i.GoodsReceiptId);
    }
}
