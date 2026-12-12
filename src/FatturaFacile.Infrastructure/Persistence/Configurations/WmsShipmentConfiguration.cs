// <copyright file="WmsShipmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps outbound shipments.
/// </summary>
public sealed class WmsShipmentConfiguration : IEntityTypeConfiguration<WmsShipment>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WmsShipment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_shipments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.CarrierServiceId).IsRequired();
        _ = builder.Property(e => e.DockDoorId);
        _ = builder.Property(e => e.ManifestId);
        _ = builder.Property(e => e.ShipmentNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RecipientName).HasMaxLength(WmsShipment.RecipientNameMaxLength).IsRequired();
        _ = builder.Property(e => e.RecipientAddress).HasMaxLength(WmsShipment.AddressMaxLength).IsRequired();
        _ = builder.Property(e => e.RecipientPostalCode).HasMaxLength(WmsShipment.PostalCodeMaxLength).IsRequired();
        _ = builder.Property(e => e.RecipientCity).HasMaxLength(WmsShipment.CityMaxLength).IsRequired();
        _ = builder.Property(e => e.RecipientPhone).HasMaxLength(WmsShipment.PhoneMaxLength);
        _ = builder.Property(e => e.DestinationCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.RateZone).HasMaxLength(WmsShipment.RateZoneMaxLength);
        _ = builder.Property(e => e.TrackingNumber).HasMaxLength(40);
        _ = builder.Property(e => e.ParcelsCount);
        _ = builder.Property(e => e.PalletsCount);
        _ = builder.Property(e => e.GrossWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.VolumetricWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.ChargeableWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.EstimatedCost).HasPrecision(12, 2);
        _ = builder.Property(e => e.Waybill);
        _ = builder.Property(e => e.LabelContent);
        _ = builder.Property(e => e.PlannedAt);
        _ = builder.Property(e => e.DispatchedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ShipmentNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.TrackingNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Status });
        _ = builder.HasIndex(e => e.CarrierServiceId);
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
