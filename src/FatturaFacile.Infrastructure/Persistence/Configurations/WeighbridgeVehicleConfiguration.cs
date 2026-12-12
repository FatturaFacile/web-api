// <copyright file="WeighbridgeVehicleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WeighbridgeVehicle"/> to "weighbridge_vehicles".
/// </summary>
public sealed class WeighbridgeVehicleConfiguration : IEntityTypeConfiguration<WeighbridgeVehicle>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WeighbridgeVehicle> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("weighbridge_vehicles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LicensePlate).HasMaxLength(WeighbridgeVehicle.PlateMaxLength).IsRequired();
        _ = builder.Property(e => e.CardNumber).HasMaxLength(WeighbridgeVehicle.CardMaxLength);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.StoredTareKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.TareRecordedOn);
        _ = builder.Property(e => e.Notes).HasMaxLength(WeighbridgeVehicle.NotesMaxLength);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LicensePlate });
    }
}
