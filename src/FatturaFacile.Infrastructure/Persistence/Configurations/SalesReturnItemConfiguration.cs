// <copyright file="SalesReturnItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesReturnItem"/> to "sales_return_items". The source lines and the product have no foreign key.
/// </summary>
public sealed class SalesReturnItemConfiguration : IEntityTypeConfiguration<SalesReturnItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesReturnItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_return_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.SalesReturnId).IsRequired();
        _ = builder.Property(i => i.DeliveryNoteItemId);
        _ = builder.Property(i => i.InvoiceItemId);
        _ = builder.Property(i => i.SalesOrderItemId);
        _ = builder.Property(i => i.ProductId);
        _ = builder.Property(i => i.Description).HasMaxLength(SalesReturnItem.DescriptionMaxLength).IsRequired();
        _ = builder.Property(i => i.Quantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.QuantityReceived).HasPrecision(18, 4);
        _ = builder.Property(i => i.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(i => i.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(i => i.DiscountPercentage).HasPrecision(5, 2);
        _ = builder.Property(i => i.Condition).HasMaxLength(20);
        _ = builder.Property(i => i.Restock);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesReturn>().WithMany().HasForeignKey(i => i.SalesReturnId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.SalesReturnId);
        _ = builder.HasIndex(i => i.DeliveryNoteItemId);
        _ = builder.HasIndex(i => i.InvoiceItemId);
    }
}
