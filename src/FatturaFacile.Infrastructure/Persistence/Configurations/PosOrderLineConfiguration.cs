// <copyright file="PosOrderLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="PosOrderLine"/>.</summary>
public sealed class PosOrderLineConfiguration : IEntityTypeConfiguration<PosOrderLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PosOrderLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pos_order_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.PosOrderId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.VariantId);
        _ = builder.Property(e => e.LotOrSerialId);
        _ = builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.BarcodeScanned).HasMaxLength(100);
        _ = builder.Property(e => e.Quantity).HasPrecision(15, 4);
        _ = builder.Property(e => e.UnitPriceNet).HasPrecision(15, 4);
        _ = builder.Property(e => e.DiscountPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.VatRateId);
        _ = builder.Property(e => e.VatRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.NetAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.PromotionDiscount).HasPrecision(15, 2);
        _ = builder.Property(e => e.VatAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.LineTotalGross).HasPrecision(15, 2);
        _ = builder.Property(e => e.Position);
        _ = builder.HasIndex(e => e.PosOrderId);
    }
}
