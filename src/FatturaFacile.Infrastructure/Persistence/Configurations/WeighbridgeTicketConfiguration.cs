// <copyright file="WeighbridgeTicketConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WeighbridgeTicket"/> to "weighbridge_tickets".
/// </summary>
public sealed class WeighbridgeTicketConfiguration : IEntityTypeConfiguration<WeighbridgeTicket>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WeighbridgeTicket> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("weighbridge_tickets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TicketNumber).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.VehicleId).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.StockItemId);
        _ = builder.Property(e => e.FirstWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.FirstWeighedAt);
        _ = builder.Property(e => e.SecondWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.SecondWeighedAt);
        _ = builder.Property(e => e.UsedStoredTare);
        _ = builder.Property(e => e.GrossKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.TareKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.NetKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.DeliveryNoteItemId);
        _ = builder.Property(e => e.BillingUom).HasMaxLength(5);
        _ = builder.Property(e => e.DensityKgM3).HasPrecision(12, 3);
        _ = builder.Property(e => e.BilledQuantity).HasPrecision(14, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WeighbridgeVehicle>().WithMany().HasForeignKey(e => e.VehicleId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<DeliveryNoteItem>().WithMany().HasForeignKey(e => e.DeliveryNoteItemId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.TicketNumber });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.VehicleId);
    }
}
