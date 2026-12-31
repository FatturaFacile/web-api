// <copyright file="AdrVehicleProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AdrVehicleProfile"/>.</summary>
public sealed class AdrVehicleProfileConfiguration : IEntityTypeConfiguration<AdrVehicleProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AdrVehicleProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adr_vehicle_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LicensePlate).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TunnelPermitCategory).HasMaxLength(1);
        _ = builder.Property(e => e.FleetVehicleId);
        _ = builder.Property(e => e.HasOrangePlates);
        _ = builder.Property(e => e.HasAdrEquipmentKit);
        _ = builder.Property(e => e.AdrVehicleCertificateExpiry);
        _ = builder.HasIndex(e => new { e.TenantId, e.LicensePlate });
    }
}
