// <copyright file="PosStockShortfallConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="PosStockShortfall"/>.</summary>
public sealed class PosStockShortfallConfiguration : IEntityTypeConfiguration<PosStockShortfall>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PosStockShortfall> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pos_stock_shortfalls");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.PosOrderId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.Quantity).HasPrecision(15, 4);
        _ = builder.Property(e => e.OpenQuantity).HasPrecision(15, 4);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.WarehouseId, e.ProductId, e.OpenQuantity });
    }
}
