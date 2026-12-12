// <copyright file="ShipmentTrackingEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ShipmentTrackingEvent"/> to "shipment_tracking_events".
/// </summary>
public sealed class ShipmentTrackingEventConfiguration : IEntityTypeConfiguration<ShipmentTrackingEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ShipmentTrackingEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("shipment_tracking_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ShipmentId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(ShipmentTrackingEvent.DescriptionMaxLength);
        _ = builder.Property(e => e.Location).HasMaxLength(ShipmentTrackingEvent.LocationMaxLength);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.Property(e => e.Source).HasMaxLength(20).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Shipment>().WithMany().HasForeignKey(e => e.ShipmentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.ShipmentId, e.Status, e.OccurredAt });
    }
}
