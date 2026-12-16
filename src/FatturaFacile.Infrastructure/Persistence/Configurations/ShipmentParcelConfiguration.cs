// <copyright file="ShipmentParcelConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps shipment parcels.
/// </summary>
public sealed class ShipmentParcelConfiguration : IEntityTypeConfiguration<ShipmentParcel>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ShipmentParcel> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("shipment_parcels");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.PackingSessionId).IsRequired();
        _ = builder.Property(e => e.SalesOrderId).IsRequired();
        _ = builder.Property(e => e.DeliveryNoteId);
        _ = builder.Property(e => e.ParcelNumber);
        _ = builder.Property(e => e.SsccCode).HasMaxLength(LoadUnit.SsccLength);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PackagingTypeCode).HasMaxLength(CartonType.CodeMaxLength);
        _ = builder.Property(e => e.LengthCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.WidthCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.HeightCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.TheoreticalWeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.ActualWeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.WeightSource).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TrackingNumber).HasMaxLength(100);
        _ = builder.Property(e => e.CarrierLabelFormat).HasMaxLength(10);
        _ = builder.Property(e => e.CarrierLabelPayload);
        _ = builder.Property(e => e.PackedAt);
        _ = builder.HasOne<PackingSession>().WithMany().HasForeignKey(e => e.PackingSessionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
