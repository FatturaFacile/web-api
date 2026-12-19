// <copyright file="TravelMileageClaimConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TravelMileageClaim"/> to the travel_mileage_claims table.</summary>
public sealed class TravelMileageClaimConfiguration : IEntityTypeConfiguration<TravelMileageClaim>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TravelMileageClaim> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("travel_mileage_claims");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.TripId);
        _ = builder.Property(e => e.TravelDate);
        _ = builder.Property(e => e.FromLocation).HasMaxLength(150);
        _ = builder.Property(e => e.ToLocation).HasMaxLength(150);
        _ = builder.Property(e => e.VehicleType).HasMaxLength(20);
        _ = builder.Property(e => e.RoundTrip);
        _ = builder.Property(e => e.DistanceKm).HasPrecision(10, 2);
        _ = builder.Property(e => e.RatePerKm).HasPrecision(10, 4);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Notes).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.TripId });
    }
}
