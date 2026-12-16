// <copyright file="ShipmentParcelItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the content of shipment parcels.
/// </summary>
public sealed class ShipmentParcelItemConfiguration : IEntityTypeConfiguration<ShipmentParcelItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ShipmentParcelItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("shipment_parcel_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ShipmentParcelId).IsRequired();
        _ = builder.Property(e => e.SalesOrderItemId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.LotId);
        _ = builder.Property(e => e.Quantity).HasPrecision(14, 4);
        _ = builder.HasOne<ShipmentParcel>().WithMany().HasForeignKey(e => e.ShipmentParcelId).OnDelete(DeleteBehavior.Cascade);
    }
}
