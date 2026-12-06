// <copyright file="SalesOrderItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesOrderItem"/> to "sales_order_items". The product and the tax code have no foreign key: the
/// products and taxes tables are not part of this API yet.
/// </summary>
public sealed class SalesOrderItemConfiguration : IEntityTypeConfiguration<SalesOrderItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesOrderItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_order_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.SalesOrderId).IsRequired();
        _ = builder.Property(i => i.Position);
        _ = builder.Property(i => i.ProductId);
        _ = builder.Property(i => i.BlanketAgreementLineId);
        _ = builder.Property(i => i.Description).HasMaxLength(SalesOrderItem.DescriptionMaxLength).IsRequired();
        _ = builder.Property(i => i.Quantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(i => i.TaxRate).HasPrecision(7, 2);
        _ = builder.Property(i => i.DiscountPercentage).HasPrecision(7, 2);
        _ = builder.Property(i => i.LineTotal).HasPrecision(18, 2);
        _ = builder.Property(i => i.QuantityDelivered).HasPrecision(18, 4);
        _ = builder.Property(i => i.QuantityReserved).HasPrecision(18, 4);
        _ = builder.Property(i => i.QuantityInvoiced).HasPrecision(18, 4);
        _ = builder.Property(i => i.TaxCodeId);
        _ = builder.Property(i => i.CostPrice).HasPrecision(18, 4);
        _ = builder.Property(i => i.Uom).HasMaxLength(SalesOrderItem.UomMaxLength).IsRequired();
        _ = builder.Property(i => i.Notes);
        _ = builder.Ignore(i => i.HasMovements);
        _ = builder.Ignore(i => i.IsLocked);
        _ = builder.Ignore(i => i.OpenQuantity);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesOrder>().WithMany().HasForeignKey(i => i.SalesOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.SalesOrderId);
        _ = builder.HasIndex(i => i.ProductId);
    }
}
