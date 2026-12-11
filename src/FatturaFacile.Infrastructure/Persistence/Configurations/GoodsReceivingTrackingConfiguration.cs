// <copyright file="GoodsReceivingTrackingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="GoodsReceivingTracking"/> to "goods_receiving_tracking".
/// </summary>
public sealed class GoodsReceivingTrackingConfiguration : IEntityTypeConfiguration<GoodsReceivingTracking>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GoodsReceivingTracking> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("goods_receiving_tracking");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.GoodsReceiptLineId).IsRequired();
        _ = builder.Property(t => t.LotNumber).HasMaxLength(GoodsReceivingTracking.LotMaxLength);
        _ = builder.Property(t => t.SerialNumber).HasMaxLength(GoodsReceivingTracking.SerialMaxLength);
        _ = builder.Property(t => t.ExpirationDate);
        _ = builder.Property(t => t.ManufacturingDate);
        _ = builder.Property(t => t.Quantity).HasPrecision(14, 4);
        _ = builder.Property(t => t.StorageLocationId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<GoodsReceivingLine>().WithMany().HasForeignKey(t => t.GoodsReceiptLineId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.TenantId, t.GoodsReceiptLineId });
        _ = builder.HasIndex(t => new { t.TenantId, t.SerialNumber });
    }
}
