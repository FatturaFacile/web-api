// <copyright file="AttGeofenceSiteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AttGeofenceSite"/>.</summary>
public sealed class AttGeofenceSiteConfiguration : IEntityTypeConfiguration<AttGeofenceSite>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AttGeofenceSite> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("att_geofence_sites");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Address).HasMaxLength(255);
        _ = builder.Property(e => e.CountryCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Latitude).HasPrecision(10, 7);
        _ = builder.Property(e => e.Longitude).HasPrecision(10, 7);
        _ = builder.Property(e => e.RadiusMeters);
        _ = builder.Property(e => e.AllowedWifiSsids).HasMaxLength(2000);
        _ = builder.Property(e => e.KioskTokenHash).HasMaxLength(64);
        _ = builder.Property(e => e.KioskTokenIssuedAt);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
    }
}
